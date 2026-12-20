using Microsoft.EntityFrameworkCore;

namespace ProductCatalog.Data;

public sealed class ProductEntity
{
    public int Id { get; private init; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    public void Update(string name, decimal price)
    {
        Name = name;
        Price = price;
    }
}

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<ProductEntity> Products => Set<ProductEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>(entity =>
        {
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(product => product.Price)
                .HasPrecision(18, 2);
        });
    }
}