namespace HierarchyData.DTOs;

public class DeleteHierarchyNodeResponseDto
{
    public Guid DeletedId { get; set; }
    public bool WasCascade { get; set; }
}