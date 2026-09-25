namespace FurnitureStoreBusinessCard.Domain.Entity;

public partial class ProjectImage
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string ImagePath { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public virtual Project Project { get; set; } = null!;
}
