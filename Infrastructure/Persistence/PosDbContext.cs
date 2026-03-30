using Microsoft.EntityFrameworkCore;
using POS.API.Domain.Entities;

namespace POS.API.Infrastructure.Persistence;

public class PosDbContext : DbContext
{
    public PosDbContext(DbContextOptions<PosDbContext> options) : base(options)
    {
    }

    // Entidades Externas
    public DbSet<Company> Companies { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<TicketItem> TicketItems { get; set; }

    // Entidades Propias (Mapeadas al esquema sales físicamente)
    public DbSet<CommandStation> CommandStations { get; set; }
    public DbSet<ProductStation> ProductStations { get; set; }
    public DbSet<Command> Commands { get; set; }
    public DbSet<CommandItem> CommandItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // El esquema por defecto para las tablas propias de POS es 'sales' (según tu SQL)
        modelBuilder.HasDefaultSchema("sales");

        // --- MAPEO DE INVENTORY (SOLO LECTURA) ---
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("companies", "inventory");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("locations", "inventory");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", "inventory");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        // --- MAPEO DE SALES (SOLO LECTURA) ---
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets", "sales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.TicketNumber).HasColumnName("ticket_number");
            entity.Property(e => e.TableCode).HasColumnName("table_code");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<TicketItem>(entity =>
        {
            entity.ToTable("ticket_items", "sales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Notes).HasColumnName("notes");
        });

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

            entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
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

            entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
            entity.HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId);
            entity.HasOne(d => d.Station).WithMany(p => p.ProductStations).HasForeignKey(d => d.StationId);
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

            entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
            entity.HasOne(d => d.Location).WithMany().HasForeignKey(d => d.LocationId);
            entity.HasOne(d => d.Ticket).WithMany().HasForeignKey(d => d.TicketId);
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
            entity.HasOne(d => d.TicketItem).WithMany().HasForeignKey(d => d.TicketItemId);
            entity.HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId);
        });
    }
}