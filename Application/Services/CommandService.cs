using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;
using POS.API.Application.Interfaces;
using POS.API.Domain.Entities;
using Shared.Core.Exceptions;

namespace POS.API.Application.Services;

public class CommandService : ICommandService
{
    private static readonly HashSet<string> AllowedCommandStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING",
        "IN_PROGRESS",
        "READY",
        "CANCELLED",
    };

    private static readonly HashSet<string> AllowedCommandItemStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "PENDING",
        "PREPARING",
        "READY",
        "CANCELLED",
    };

    private static readonly HashSet<string> TerminalCommandItemStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "READY",
        "CANCELLED",
    };

    private readonly IUnitOfWork _uow;

    public CommandService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<CommandResponseDto> SendCommandAsync(int companyId, SendCommandRequest request)
    {
        if (request.LocationId <= 0) throw new DomainException("LocationId inválido para enviar comanda.");
        if (request.TicketId <= 0) throw new DomainException("TicketId inválido para enviar comanda.");
        if (request.StationId <= 0) throw new DomainException("StationId inválido para enviar comanda.");
        if (request.Items == null || request.Items.Count == 0)
        {
            throw new DomainException("La comanda debe tener al menos un item.");
        }

        var ticket = await _uow.Tickets.GetByIdAsync(request.TicketId);
        if (ticket == null || ticket.CompanyId != companyId)
        {
            throw new NotFoundException("Ticket no encontrado para la empresa seleccionada.");
        }

        var station = await _uow.CommandStations.GetByIdAsync(request.StationId);
        if (station == null || station.CompanyId != companyId || !station.Active)
        {
            throw new NotFoundException("Estación de comanda no encontrada o inactiva.");
        }

        var requestedItemIds = request.Items.Select(i => i.TicketItemId).Distinct().ToList();
        var ticketItems = (await _uow.TicketItems.GetAllAsync(i => requestedItemIds.Contains(i.Id))).ToList();
        var ticketItemsMap = ticketItems.ToDictionary(i => i.Id, i => i);

        foreach (var item in request.Items)
        {
            if (item.TicketItemId <= 0) throw new DomainException("Cada item debe tener TicketItemId válido.");
            if (item.ProductId <= 0) throw new DomainException("Cada item debe tener ProductId válido.");
            if (item.Quantity <= 0) throw new DomainException("Cada item debe tener cantidad mayor a cero.");

            if (!ticketItemsMap.TryGetValue(item.TicketItemId, out var ticketItem))
            {
                throw new NotFoundException($"No existe ticket_item con id {item.TicketItemId}.");
            }

            if (ticketItem.TicketId != request.TicketId)
            {
                throw new DomainException($"El item {item.TicketItemId} no pertenece al ticket {request.TicketId}.");
            }

            if (ticketItem.ProductId != item.ProductId)
            {
                throw new DomainException($"El item {item.TicketItemId} no coincide con el productId enviado.");
            }

            if (string.Equals(ticketItem.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException($"El item {item.TicketItemId} está cancelado y no puede enviarse a comanda.");
            }
        }

        var command = new Command
        {
            CompanyId = companyId,
            LocationId = request.LocationId,
            TicketId = request.TicketId,
            StationId = request.StationId,
            CommandNumber = BuildCommandNumber(),
            Status = "PENDING",
            IsReorder = request.IsReorder,
            CreatedAt = DateTime.UtcNow,
            SentAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = request.Items.Select(i => new CommandItem
            {
                TicketItemId = i.TicketItemId,
                ProductId = i.ProductId,
                Quantity = i.Quantity > 0 ? i.Quantity : 1,
                Status = "PENDING",
                Notes = i.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }).ToList()
        };

        await _uow.Commands.AddAsync(command);
        await _uow.SaveAsync();

        return await GetCommandResponseDtoAsync(companyId, command.Id);
    }

    public async Task<List<CommandResponseDto>> GetActiveCommandsAsync(int companyId, int stationId, int? locationId = null)
    {
        var commands = await _uow.CommandQueries.GetActiveCommandsByStationAsync(companyId, stationId, locationId);
        return commands.Select(MapToResponse).ToList();
    }

    public async Task<List<CommandResponseDto>> GetCommandHistoryAsync(int companyId, int locationId, int take = 100)
    {
        var commands = await _uow.CommandQueries.GetCommandHistoryByLocationAsync(companyId, locationId, take);
        return commands.Select(MapToResponse).ToList();
    }

    public async Task<CommandResponseDto> UpdateCommandStatusAsync(int companyId, int commandId, UpdateCommandStatusRequest request)
    {
        var command = await _uow.CommandQueries.GetCommandWithDetailsAsync(companyId, commandId);
        if (command == null) throw new NotFoundException("Comanda no encontrada.");

        var nextStatus = NormalizeCommandStatus(request.Status);
        var now = DateTime.UtcNow;

        command.Status = nextStatus;
        command.UpdatedAt = now;

        if (nextStatus == "READY") command.ReadyAt = now;

        // Si la comanda completa está READY, todos sus items también lo están
        if (nextStatus == "READY")
        {
            foreach (var item in command.Items)
            {
                if (!string.Equals(item.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase))
                {
                    item.Status = "READY";
                }

                item.UpdatedAt = now;
                _uow.CommandItems.Update(item);
            }

            await SyncTicketItemsAsync(
                command.Items.Where(item => !string.Equals(item.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase)),
                "READY");
        }

        if (nextStatus == "CANCELLED")
        {
            foreach (var item in command.Items)
            {
                item.Status = "CANCELLED";
                item.UpdatedAt = now;
                _uow.CommandItems.Update(item);
            }

            await SyncTicketItemsAsync(command.Items, "CANCELLED");
        }

        _uow.Commands.Update(command);
        await _uow.SaveAsync();

        return MapToResponse(command);
    }

    public async Task<CommandResponseDto> UpdateCommandItemStatusAsync(int companyId, int commandId, int itemId, UpdateCommandItemStatusRequest request)
    {
        var command = await _uow.CommandQueries.GetCommandWithDetailsAsync(companyId, commandId);
        if (command == null) throw new NotFoundException("Comanda no encontrada.");

        var item = command.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) throw new NotFoundException("Item de comanda no encontrado.");

        var nextStatus = NormalizeCommandItemStatus(request.Status);

        item.Status = nextStatus;
        item.UpdatedAt = DateTime.UtcNow;

        _uow.CommandItems.Update(item);
        await SyncTicketItemsAsync(new[] { item }, nextStatus);

        var normalizedItemStatuses = command.Items
            .Select(i => string.IsNullOrWhiteSpace(i.Status) ? string.Empty : i.Status.Trim().ToUpperInvariant())
            .ToList();

        // Si todos los items están listos o cancelados, cerrar comanda.
        if (normalizedItemStatuses.All(status => TerminalCommandItemStatuses.Contains(status)))
        {
            if (normalizedItemStatuses.All(status => status == "CANCELLED"))
            {
                command.Status = "CANCELLED";
            }
            else
            {
                command.Status = "READY";
                command.ReadyAt = DateTime.UtcNow;
            }

            command.UpdatedAt = DateTime.UtcNow;
            _uow.Commands.Update(command);
        }
        else if (normalizedItemStatuses.Any(status => status == "PREPARING"))
        {
            command.Status = "IN_PROGRESS";
            command.UpdatedAt = DateTime.UtcNow;
            _uow.Commands.Update(command);
        }
        else if (normalizedItemStatuses.Any(status => status == "PENDING"))
        {
            command.Status = "PENDING";
            command.UpdatedAt = DateTime.UtcNow;
            _uow.Commands.Update(command);
        }

        await _uow.SaveAsync();
        return MapToResponse(command);
    }

    private async Task<CommandResponseDto> GetCommandResponseDtoAsync(int companyId, int commandId)
    {
        var command = await _uow.CommandQueries.GetCommandWithDetailsAsync(companyId, commandId);
        return MapToResponse(command!);
    }

    private static string BuildCommandNumber()
    {
        // Evita colisiones al crear varias comandas en el mismo segundo.
        return $"CMD-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
    }

    private static string NormalizeCommandStatus(string? status)
    {
        var normalized = string.IsNullOrWhiteSpace(status) ? string.Empty : status.Trim().ToUpperInvariant();
        if (!AllowedCommandStatuses.Contains(normalized))
        {
            throw new DomainException("Estado de comanda inválido.");
        }

        return normalized;
    }

    private static string NormalizeCommandItemStatus(string? status)
    {
        var normalized = string.IsNullOrWhiteSpace(status) ? string.Empty : status.Trim().ToUpperInvariant();
        if (!AllowedCommandItemStatuses.Contains(normalized))
        {
            throw new DomainException("Estado de item de comanda inválido.");
        }

        return normalized;
    }

    private async Task SyncTicketItemsAsync(IEnumerable<CommandItem> commandItems, string commandItemStatus)
    {
        var targetTicketStatus = MapCommandItemStatusToTicketStatus(commandItemStatus);
        if (string.IsNullOrWhiteSpace(targetTicketStatus))
        {
            return;
        }

        foreach (var commandItem in commandItems)
        {
            if (commandItem.TicketItemId <= 0)
            {
                continue;
            }

            var ticketItem = await _uow.TicketItems.GetByIdAsync(commandItem.TicketItemId);
            if (ticketItem == null)
            {
                continue;
            }

            ticketItem.Status = targetTicketStatus;
            _uow.TicketItems.Update(ticketItem);
        }
    }

    private static string? MapCommandItemStatusToTicketStatus(string commandItemStatus)
    {
        var normalized = string.IsNullOrWhiteSpace(commandItemStatus)
            ? string.Empty
            : commandItemStatus.Trim().ToUpperInvariant();

        return normalized switch
        {
            "PREPARING" => "IN_COMMAND",
            "READY" => "SERVED",
            "CANCELLED" => "CANCELLED",
            _ => null,
        };
    }

    private static CommandResponseDto MapToResponse(Command c)
    {
        return new CommandResponseDto
        {
            Id = c.Id,
            TicketId = c.TicketId,
            StationId = c.StationId,
            StationName = c.Station?.Name ?? string.Empty,
            CommandNumber = c.CommandNumber,
            Status = c.Status,
            IsReorder = c.IsReorder,
            CreatedAt = c.CreatedAt,
            SentAt = c.SentAt,
            ReadyAt = c.ReadyAt,
            UpdatedAt = c.UpdatedAt,
            Items = c.Items.Select(i => new CommandItemResponseDto
            {
                Id = i.Id,
                TicketItemId = i.TicketItemId,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                Quantity = i.Quantity,
                Status = i.Status,
                Notes = i.Notes
            }).ToList()
        };
    }
}
