namespace APBD_Kolokwium.DTOs;

public class CustomerPurchasesDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public List<PurchaseDto> Purchases { get; set; } = null!;
}

public class PurchaseDto
{
    public DateTime Date { get; set; }
    public int? Rating { get; set; }
    public decimal Price { get; set; }
    public PurchaseWashingMachineDto WashingMachine { get; set; } = null!;
    public PurchaseProgramDto Program { get; set; } = null!;
}

public class PurchaseWashingMachineDto
{
    public string Serial { get; set; } = null!;
    public decimal MaxWeight { get; set; }
}

public class PurchaseProgramDto
{
    public string Name { get; set; } = null!;
    public int Duration { get; set; }
}