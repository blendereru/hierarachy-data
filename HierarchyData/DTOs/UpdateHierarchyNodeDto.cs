namespace HierarchyData.DTOs;

public class UpdateHierarchyNodeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}