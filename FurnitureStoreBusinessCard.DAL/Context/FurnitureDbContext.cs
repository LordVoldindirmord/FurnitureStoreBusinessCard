using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Context;

public partial class FurnitureDbContext : DbContext
{
    public FurnitureDbContext(DbContextOptions<FurnitureDbContext> options) : base(options) { }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<ConsultationRequest> ConsultationRequests { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectImage> ProjectImages { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserToken> UserTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsultationRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("consultation_requests_pkey");

            entity.ToTable("consultation_requests");

            entity.HasIndex(e => new { e.IsProcessed, e.CreatedAt }, "idx_consultation_status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientName)
                .HasMaxLength(255)
                .HasColumnName("client_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.IsProcessed).HasColumnName("is_processed");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.ProcessedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("processed_at");
            entity.Property(e => e.ProcessedBy).HasColumnName("processed_by");

            entity.HasOne(d => d.ProcessedByNavigation).WithMany(p => p.ConsultationRequests)
                .HasForeignKey(d => d.ProcessedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("consultation_requests_processed_by_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.HasIndex(e => new { e.CategoryId, e.DisplayOrder }, "idx_projects_category");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.FullDescription).HasColumnName("full_description");
            entity.Property(e => e.MainImage)
                .HasMaxLength(500)
                .HasColumnName("main_image");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .HasColumnName("short_description");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Category).WithMany(p => p.Projects)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("projects_category_id_fkey");
        });

        modelBuilder.Entity<ProjectImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_images_pkey");

            entity.ToTable("project_images");

            entity.HasIndex(e => new { e.ProjectId, e.DisplayOrder }, "idx_images_project");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");
            entity.Property(e => e.ImagePath)
                .HasMaxLength(500)
                .HasColumnName("image_path");
            entity.Property(e => e.ProjectId).HasColumnName("project_id");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectImages)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("project_images_project_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.EmailConfirmedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("email_confirmed_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsEmailConfirmed).HasColumnName("is_email_confirmed");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.UserRole)
                .HasMaxLength(50)
                .HasDefaultValueSql("'user'::character varying")
                .HasColumnName("user_role")
                .HasConversion(
                e => ConvertUserRoleToString(e), // enum -> БД
                e => ConvertStringToUserRole(e)); // БД -> enum
        });

        modelBuilder.Entity<UserToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_tokens_pkey");

            entity.ToTable("user_tokens");

            entity.HasIndex(e => e.UserId, "idx_user_tokens_user");

            entity.HasIndex(e => e.Token, "user_tokens_token_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("expires_at");
            entity.Property(e => e.IsUsed).HasColumnName("is_used");
            entity.Property(e => e.Token)
                .HasMaxLength(128)
                .HasColumnName("token");
            entity.Property(e => e.TokenType)
                .HasMaxLength(20)
                .HasColumnName("token_type")
                .HasConversion(
                e => ConvertTokenTypeToString(e), // enum -> БД
                e => ConvertStringToTokenType(e)); // БД -> enum
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.UserTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_tokens_user_id_fkey");
        });
    }

    // Вспомогательные методы для конвертации enum
    private static string ConvertUserRoleToString(UserRole role)
    {
        return role switch
        {
            UserRole.User => "user",
            UserRole.Manager => "manager",
            UserRole.Admin => "admin",
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Неизвестная роль при парсинге в БД"),
        };
    }

    private static UserRole ConvertStringToUserRole(string role)
    {
        return role switch
        {
            "user" => UserRole.User,
            "manager" => UserRole.Manager,
            "admin" => UserRole.Admin,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Неизвестная роль при парсинге из БД"),
        };
    }

    private static string ConvertTokenTypeToString(TokenType type)
    {
        return type switch
        {
            TokenType.EmailConfirm => "email_confirm",
            TokenType.PasswordReset => "password_reset",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип токена при парсинге в БД"),
        };
    }

    private static TokenType ConvertStringToTokenType(string type)
    {
        return type switch
        {
            "email_confirm" => TokenType.EmailConfirm,
            "password_reset" => TokenType.PasswordReset,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип токена при парсинге из БД"),
        };
    }
}