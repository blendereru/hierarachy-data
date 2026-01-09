namespace HierarchyData.DTOs;

public class CreateHierarchyNodeDto
{
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
}
