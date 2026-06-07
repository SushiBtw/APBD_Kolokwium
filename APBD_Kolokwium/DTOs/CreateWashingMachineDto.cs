using System.ComponentModel.DataAnnotations;

namespace APBD_Kolokwium.DTOs;

public class CreateWashingMachineDto
{
    [Required] public WashingMachineInfoDto WashingMachine { get; set; } = null!;

    [Required]
    [MinLength(1, ErrorMessage = "At least one program is required while creating a washing machine")]
    public List<AvailableProgramInputDto> AvailablePrograms { get; set; } = null!;
}

public class WashingMachineInfoDto
{
    [Required]
    [Range(8, double.MaxValue, ErrorMessage = "Max Weight must be at least 8.00")]
    public decimal MaxWeight { get; set; }

    [Required] [MaxLength(100)] public string SerialNumber { get; set; } = null!;
}

public class AvailableProgramInputDto
{
    [Required] public string ProgramName { get; set; } = null!;

    [Range(0.01, 25, ErrorMessage = "Price cannot exceed 25.00")]
    public decimal Price { get; set; }
}