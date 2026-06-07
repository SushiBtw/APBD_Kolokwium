using APBD_Kolokwium.DTOs;

namespace APBD_Kolokwium.Services;

public interface IDbService
{
    Task<CustomerPurchasesDto> GetCustomerPurchasesAsync(int id);
    Task<CreateWashingMachineResponseDto> CreateWashingMachineAsync(CreateWashingMachineDto dto);
}