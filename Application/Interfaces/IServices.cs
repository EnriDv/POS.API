using POS.API.Application.DTOs;

namespace POS.API.Application.Interfaces;

public interface IPosAdminService
{
    // Estaciones
    Task<List<CommandStationResponse>> GetStationsAsync(int companyId);
    Task<CommandStationResponse> CreateStationAsync(int companyId, CreateCommandStationRequest request);
    Task UpdateStationAsync(int companyId, int stationId, CreateCommandStationRequest request);
    Task DeleteStationAsync(int companyId, int stationId);

    // Ruteo de Productos a Estaciones
    Task<List<ProductStationResponse>> GetProductStationsAsync(int companyId);
    Task<ProductStationResponse> AssignProductToStationAsync(int companyId, CreateProductStationRequest request);
    Task RemoveProductFromStationAsync(int companyId, int productStationId);
}

public interface ICommandService
{
    Task<CommandResponse> SendCommandAsync(int companyId, SendCommandRequest request);
    Task<List<CommandResponse>> GetActiveCommandsAsync(int companyId, int stationId, int? locationId = null);
    Task<List<CommandResponse>> GetCommandHistoryAsync(int companyId, int locationId, int take = 100);
    Task<CommandResponse> UpdateCommandStatusAsync(int companyId, int commandId, UpdateCommandStatusRequest request);
    Task<CommandResponse> UpdateCommandItemStatusAsync(int companyId, int commandId, int itemId, UpdateCommandItemStatusRequest request);
}