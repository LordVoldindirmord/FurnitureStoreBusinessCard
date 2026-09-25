namespace FurnitureStoreBusinessCard.Domain.Entity;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
