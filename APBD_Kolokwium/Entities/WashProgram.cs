using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Kolokwium.Entities;

[Table("Program")]
public class WashProgram
{
    [Key] public int ProgramId { get; set; }

    [MaxLength(50)] public string Name { get; set; } = null!;

    public int DurationMinutes { get; set; }

    public int TemperatureCelsius { get; set; }

    public ICollection<AvailableProgram> AvailablePrograms { get; set; } = null!;
}