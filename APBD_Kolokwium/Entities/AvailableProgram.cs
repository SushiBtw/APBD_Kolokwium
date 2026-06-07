using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Kolokwium.Entities;

[Table("Available_Program")]
public class AvailableProgram
{
    [Key] public int AvailableProgramId { get; set; }

    [ForeignKey(nameof(WashingMachine))] public int WashingMachineId { get; set; }

    [ForeignKey(nameof(WashProgram))] public int ProgramId { get; set; }

    [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }

    public WashingMachine WashingMachine { get; set; } = null!;
    public WashProgram WashProgram { get; set; } = null!;

    public ICollection<PurchaseHistory> PurchaseHistories { get; set; } = null!;
}