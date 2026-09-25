using System;
using System.Collections.Generic;

namespace FurnitureStoreBusinessCard.Domain.Entity;

public partial class ConsultationRequest
{
    public int Id { get; set; }

    public string ClientName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Message { get; set; }

    public bool IsProcessed { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int? ProcessedBy { get; set; }

    public virtual User? ProcessedByNavigation { get; set; }
}
