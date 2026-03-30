using POS.API.Domain.Entities;
using System.Linq.Expressions;

namespace POS.API.Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public interface ICommandRepository
{
    Task<Command?> GetCommandWithDetailsAsync(int companyId, int commandId);
    Task<List<Command>> GetActiveCommandsByStationAsync(int companyId, int stationId, int? locationId = null);
    Task<List<Command>> GetCommandHistoryByLocationAsync(int companyId, int locationId, int take);
}

public interface IUnitOfWork
{
    IGenericRepository<Company> Companies { get; }
    IGenericRepository<Location> Locations { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Ticket> Tickets { get; }
    IGenericRepository<TicketItem> TicketItems { get; }
    
    IGenericRepository<CommandStation> CommandStations { get; }
    IGenericRepository<ProductStation> ProductStations { get; }
    IGenericRepository<Command> Commands { get; }
    IGenericRepository<CommandItem> CommandItems { get; }
    
    ICommandRepository CommandQueries { get; }
    
    Task SaveAsync();
}