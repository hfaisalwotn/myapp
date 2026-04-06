using DocsPortal.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DocsPortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<DocumentVersion> DocumentVersions => Set<DocumentVersion>();
    public DbSet<DocumentationPage> DocumentationPages => Set<DocumentationPage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => p.Slug).IsUnique();
            e.Property(p => p.Name).HasMaxLength(255).IsRequired();
            e.Property(p => p.Slug).HasMaxLength(100).IsRequired();
            e.Property(p => p.Description).HasMaxLength(1000);
            e.Property(p => p.IconCssClass).HasMaxLength(100);
        });

        builder.Entity<DocumentVersion>(e =>
        {
            e.HasKey(v => v.Id);
            e.HasIndex(v => new { v.ProductId, v.Slug }).IsUnique();
            e.Property(v => v.VersionNumber).HasMaxLength(50).IsRequired();
            e.Property(v => v.Slug).HasMaxLength(50).IsRequired();
            e.HasOne(v => v.Product)
                .WithMany(p => p.Versions)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DocumentationPage>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => new { p.VersionId, p.Slug }).IsUnique();
            e.Property(p => p.Title).HasMaxLength(255).IsRequired();
            e.Property(p => p.Slug).HasMaxLength(255).IsRequired();
            e.Property(p => p.Language).HasMaxLength(10).HasDefaultValue("en");
            e.HasOne(p => p.Version)
                .WithMany(v => v.Pages)
                .HasForeignKey(p => p.VersionId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.ParentPage)
                .WithMany(p => p.ChildPages)
                .HasForeignKey(p => p.ParentPageId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
