using POS.API.Application.DTOs;
using POS.API.Application.Interfaces;
using POS.API.Domain.Entities;
using Shared.Core.Exceptions;

namespace POS.API.Application.Services;

public class PosAdminService : IPosAdminService
{
    private readonly IUnitOfWork _uow;

    public PosAdminService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<CommandStationResponse>> GetStationsAsync(int companyId)
    {
        var stations = await _uow.CommandStations.GetAllAsync(s => s.CompanyId == companyId && s.Active);
        return stations.Select(s => new CommandStationResponse
        {
            Id = s.Id, Code = s.Code, Name = s.Name, StationType = s.StationType, Description = s.Description, Active = s.Active
        }).ToList();
    }

    public async Task<CommandStationResponse> CreateStationAsync(int companyId, CreateCommandStationRequest request)
    {
        var station = new CommandStation
        {
            CompanyId = companyId,
            Code = request.Code,
            Name = request.Name,
            StationType = request.StationType,
            Description = request.Description,
            Active = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _uow.CommandStations.AddAsync(station);
        await _uow.SaveAsync();

        return new CommandStationResponse { Id = station.Id, Code = station.Code, Name = station.Name, StationType = station.StationType };
    }

    public async Task UpdateStationAsync(int companyId, int stationId, CreateCommandStationRequest request)
    {
        var station = await _uow.CommandStations.GetByIdAsync(stationId);
        if (station == null || station.CompanyId != companyId) throw new NotFoundException("Estación no encontrada.");

        station.Code = request.Code;
        station.Name = request.Name;
        station.StationType = request.StationType;
        station.Description = request.Description;
        station.UpdatedAt = DateTime.UtcNow;

        _uow.CommandStations.Update(station);
        await _uow.SaveAsync();
    }

    public async Task DeleteStationAsync(int companyId, int stationId)
    {
        var station = await _uow.CommandStations.GetByIdAsync(stationId);
        if (station == null || station.CompanyId != companyId) throw new NotFoundException("Estación no encontrada.");

        station.Active = false; // Soft delete
        station.UpdatedAt = DateTime.UtcNow;

        _uow.CommandStations.Update(station);
        await _uow.SaveAsync();
    }

    public async Task<List<ProductStationResponse>> GetProductStationsAsync(int companyId)
    {
        var routings = await _uow.ProductStations.GetAllAsync(p => p.CompanyId == companyId && p.Active, "Product,Station");
        return routings.Select(r => new ProductStationResponse
        {
            Id = r.Id,
            ProductId = r.ProductId,
            ProductName = r.Product?.Name ?? "N/A",
            StationId = r.StationId,
            StationName = r.Station?.Name ?? "N/A",
            Active = r.Active
        }).ToList();
    }

    public async Task<ProductStationResponse> AssignProductToStationAsync(int companyId, CreateProductStationRequest request)
    {
        var mapping = new ProductStation
        {
            CompanyId = companyId,
            ProductId = request.ProductId,
            StationId = request.StationId,
            Active = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _uow.ProductStations.AddAsync(mapping);
        await _uow.SaveAsync();

        return new ProductStationResponse { Id = mapping.Id, ProductId = mapping.ProductId, StationId = mapping.StationId, Active = true };
    }

    public async Task RemoveProductFromStationAsync(int companyId, int productStationId)
    {
        var mapping = await _uow.ProductStations.GetByIdAsync(productStationId);
        if (mapping == null || mapping.CompanyId != companyId) throw new NotFoundException("Asignación no encontrada.");

        mapping.Active = false;
        mapping.UpdatedAt = DateTime.UtcNow;

        _uow.ProductStations.Update(mapping);
        await _uow.SaveAsync();
    }
}