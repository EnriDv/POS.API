using Microsoft.EntityFrameworkCore;
using POS.API.Domain.Entities;

namespace POS.API.Infrastructure.Persistence;

public class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options) : base(options)
    {
    }

    // SOLO ENTIDADES PROPIAS DE POS (estos son del schema sales pero creados por este contexto)
    public DbSet<CommandStation> CommandStations { get; set; }
    public DbSet<ProductStation> ProductStations { get; set; }
    public DbSet<Command> Commands { get; set; }
    public DbSet<CommandItem> CommandItems { get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // El esquema por defecto para las tablas propias de POS es 'sales'
        modelBuilder.HasDefaultSchema("sales");

        // --- MAPEO DE ENTIDADES PROPIAS DE POS ---
        modelBuilder.Entity<CommandStation>(entity =>
        {
            entity.ToTable("command_stations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.StationType).HasColumnName("station_type");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<ProductStation>(entity =>
        {
            entity.ToTable("product_stations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.StationId).HasColumnName("station_id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Command>(entity =>
        {
            entity.ToTable("commands");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.StationId).HasColumnName("station_id");
            entity.Property(e => e.CommandNumber).HasColumnName("command_number");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.IsReorder).HasColumnName("is_reorder");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.SentAt).HasColumnName("sent_at");
            entity.Property(e => e.ReadyAt).HasColumnName("ready_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.Station).WithMany(p => p.Commands).HasForeignKey(d => d.StationId);
        });

        modelBuilder.Entity<CommandItem>(entity =>
        {
            entity.ToTable("command_items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CommandId).HasColumnName("command_id");
            entity.Property(e => e.TicketItemId).HasColumnName("ticket_item_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.Command).WithMany(p => p.Items).HasForeignKey(d => d.CommandId);
        });
    }
}