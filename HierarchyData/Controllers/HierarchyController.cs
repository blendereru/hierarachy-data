using HierarchyData.Data;
using HierarchyData.DTOs;
using HierarchyData.Models;
using Microsoft.AspNetCore.Mvc;

namespace HierarchyData.Controllers;

public class HierarchyController : Controller
{
    private readonly ApplicationContext _db;
    public HierarchyController(ApplicationContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    public IActionResult Index()
    {
        var roots = _db.HierarchyItems
            .Where(x => x.ParentId == null)
            .Select(x => new HierarchyNodeDto
            {
                Id = x.Id,
                Name = x.Name,
                ParentId = x.ParentId,
                HasChildren = _db.HierarchyItems.Any(c => c.ParentId == x.Id)
            })
            .ToList();

        var model = new HierarchyRootResponseDto
        {
            Items = roots
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult GetAllForSelect()
    {
        var allItems = _db.HierarchyItems
            .OrderBy(x => x.Name)
            .Select(x => new { id = x.Id, name = x.Name })
            .ToList();

        return Json(allItems);
    }
    
    [HttpGet]
    public IActionResult GetChildren(Guid parentId)
    {
        var children = _db.HierarchyItems
            .Where(x => x.ParentId == parentId)
            .Select(x => new HierarchyNodeDto
            {
                Id = x.Id,
                Name = x.Name,
                ParentId = x.ParentId,
                HasChildren = _db.HierarchyItems.Any(c => c.ParentId == x.Id)
            })
            .ToList();

        return PartialView("_NodeList", children);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateHierarchyNodeDto dto)
    {
        var entity = new HierarchyItem
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            ParentId = dto.ParentId
        };

        _db.HierarchyItems.Add(entity);
        await _db.SaveChangesAsync();

        var response = new CreateHierarchyNodeResponseDto
        {
            CreatedNode = new HierarchyNodeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ParentId = entity.ParentId,
                HasChildren = false
            }
        };

        return Json(response);
    }
    
    [HttpPost]
    public async Task<IActionResult> Edit(UpdateHierarchyNodeDto dto)
    {
        var entity = _db.HierarchyItems.FirstOrDefault(x => x.Id == dto.Id);
        if (entity == null)
            return NotFound();

        entity.Name = dto.Name;
        entity.ParentId = dto.ParentId;

        await _db.SaveChangesAsync();

        var response = new UpdateHierarchyNodeResponseDto
        {
            UpdatedNode = new HierarchyNodeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                ParentId = entity.ParentId,
                HasChildren = _db.HierarchyItems.Any(c => c.ParentId == entity.Id)
            }
        };

        return Json(response);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(DeleteHierarchyNodeDto dto)
    {
        DeleteChildlrenRecursively(dto.Id);
        await _db.SaveChangesAsync();

        return Json(new DeleteHierarchyNodeResponseDto
        {
            DeletedId = dto.Id,
            WasCascade = true
        });
    }

    private void DeleteChildlrenRecursively(Guid id)
    {
        var children = _db.HierarchyItems
            .Where(x => x.ParentId == id)
            .Select(x => x.Id)
            .ToList();

        foreach (var childId in children)
            DeleteChildlrenRecursively(childId);

        var entity = _db.HierarchyItems.Find(id);
        if (entity != null)
            _db.HierarchyItems.Remove(entity);
    }
}