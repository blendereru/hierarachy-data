namespace HierarchyData.DTOs;

public class HierarchyNodeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public bool HasChildren { get; set; }
}