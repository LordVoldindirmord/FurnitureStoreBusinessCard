namespace FurnitureStoreBusinessCard.Domain.Entity;

public partial class Project
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public string? ShortDescription { get; set; }

    public string MainImage { get; set; } = null!;

    public string? FullDescription { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ProjectImage> ProjectImages { get; set; } = new List<ProjectImage>();
}
