using Microsoft.EntityFrameworkCore;
using POS.API.Application.Interfaces;
using POS.API.Domain.Entities;
using POS.API.Infrastructure.Persistence;

namespace POS.API.Infrastructure.Repositories;

public class CommandRepository : ICommandRepository
{
    private readonly PosDbContext _ctx;
    public CommandRepository(PosDbContext ctx) => _ctx = ctx;

    public async Task<Command?> GetCommandWithDetailsAsync(int companyId, int commandId)
    {
        return await _ctx.Commands
            .Include(c => c.Station)
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == commandId);
    }

    public async Task<List<Command>> GetActiveCommandsByStationAsync(int companyId, int stationId, int? locationId = null)
    {
        return await _ctx.Commands
            .Include(c => c.Station)
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .Where(c =>
                c.CompanyId == companyId &&
                c.StationId == stationId &&
                c.Status != "CANCELLED" &&
                c.Status != "READY" &&
                (locationId == null || c.LocationId == locationId.Value))
            .OrderBy(c => c.CreatedAt) // KDS muestra los más antiguos primero (FIFO)
            .ToListAsync();
    }

    public async Task<List<Command>> GetCommandHistoryByLocationAsync(int companyId, int locationId, int take)
    {
        var safeTake = Math.Clamp(take, 1, 500);

        return await _ctx.Commands
            .Include(c => c.Station)
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .Where(c => c.CompanyId == companyId && c.LocationId == locationId && (c.Status == "READY" || c.Status == "CANCELLED"))
            .OrderByDescending(c => c.UpdatedAt)
            .Take(safeTake)
            .ToListAsync();
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly PosDbContext _context;

    public IGenericRepository<Company> Companies { get; }
    public IGenericRepository<Location> Locations { get; }
    public IGenericRepository<Product> Products { get; }
    public IGenericRepository<Ticket> Tickets { get; }
    public IGenericRepository<TicketItem> TicketItems { get; }
    
    public IGenericRepository<CommandStation> CommandStations { get; }
    public IGenericRepository<ProductStation> ProductStations { get; }
    public IGenericRepository<Command> Commands { get; }
    public IGenericRepository<CommandItem> CommandItems { get; }
    
    public ICommandRepository CommandQueries { get; }

    public UnitOfWork(PosDbContext context)
    {
        _context = context;
        Companies = new GenericRepository<Company>(_context);
        Locations = new GenericRepository<Location>(_context);
        Products = new GenericRepository<Product>(_context);
        Tickets = new GenericRepository<Ticket>(_context);
        TicketItems = new GenericRepository<TicketItem>(_context);
        
        CommandStations = new GenericRepository<CommandStation>(_context);
        ProductStations = new GenericRepository<ProductStation>(_context);
        Commands = new GenericRepository<Command>(_context);
        CommandItems = new GenericRepository<CommandItem>(_context);
        
        CommandQueries = new CommandRepository(_context);
    }

    public async Task SaveAsync() => await _context.SaveChangesAsync();
}