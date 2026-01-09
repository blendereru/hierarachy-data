namespace HierarchyData.DTOs;

public class HierarchyChildrenResponseDto
{
    public Guid ParentId { get; set; }
    public List<HierarchyNodeDto> Items { get; set; }
}
