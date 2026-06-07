namespace APBD_Kolokwium.DTOs;

public class CreateWashingMachineResponseDto
{
    public int WashingMachineId { get; set; }
    public decimal MaxWeight { get; set; }
    public string SerialNumber { get; set; } = null!;
    public List<CreatedAvailableProgramDto> AvailablePrograms { get; set; } = null!;
}

public class CreatedAvailableProgramDto
{
    public int AvailableProgramId { get; set; }
    public string ProgramName { get; set; } = null!;
    public decimal Price { get; set; }
}