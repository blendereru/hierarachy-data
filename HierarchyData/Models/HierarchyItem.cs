namespace HierarchyData.Models;

public class HierarchyItem
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid? ParentId { get; set; }
    public HierarchyItem Parent { get; set; }
    public ICollection<HierarchyItem> Children { get; set; }
}
