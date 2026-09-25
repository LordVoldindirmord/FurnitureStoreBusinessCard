using FurnitureStoreBusinessCard.Domain.Enum;

namespace FurnitureStoreBusinessCard.Domain.Entity;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsEmailConfirmed { get; set; }

    public DateTime? EmailConfirmedAt { get; set; }

    public UserRole UserRole { get; set; }

    public virtual ICollection<ConsultationRequest> ConsultationRequests { get; set; } = new List<ConsultationRequest>();

    public virtual ICollection<UserToken> UserTokens { get; set; } = new List<UserToken>();
}
