using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;

namespace POS.API.Application.Interfaces;

public interface IPosSettingsService
{
    Task<SettingsResponseDto> GetSettingsAsync(int companyId);
    Task<SettingsResponseDto> UpdateTaxRateAsync(int companyId, UpdateTaxSettingRequest request);
}
