using APBD_Kolokwium.Data;
using APBD_Kolokwium.DTOs;
using APBD_Kolokwium.Entities;
using APBD_Kolokwium.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace APBD_Kolokwium.Services;

public class DbService : IDbService
{
    private readonly DatabaseContext _context;

    public DbService(DatabaseContext context)
    {
        _context = context;
    }

    // GET /api/customers/{id:int}/purchases
    public async Task<CustomerPurchasesDto> GetCustomerPurchasesAsync(int id)
    {
        var customer = await _context.Customers
            .Where(c => c.CustomerId == id)
            .Select(c => new CustomerPurchasesDto
            {
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Purchases = c.PurchaseHistories.Select(ph => new PurchaseDto
                {
                    Date = ph.PurchaseDate,
                    Rating = ph.Rating,
                    Price = ph.AvailableProgram.Price,
                    WashingMachine = new PurchaseWashingMachineDto
                    {
                        Serial = ph.AvailableProgram.WashingMachine.SerialNumber,
                        MaxWeight = ph.AvailableProgram.WashingMachine.MaxWeight
                    },
                    Program = new PurchaseProgramDto
                    {
                        Name = ph.AvailableProgram.WashProgram.Name,
                        Duration = ph.AvailableProgram.WashProgram.DurationMinutes
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (customer is null)
            throw new NotFoundException($"Customer {id} not found.");

        return customer;
    }

    // POST /api/washing-machines
    public async Task<CreateWashingMachineResponseDto> CreateWashingMachineAsync(CreateWashingMachineDto dto)
    {
        if (await _context.WashingMachines.AnyAsync(wm => wm.SerialNumber == dto.WashingMachine.SerialNumber))
            throw new ConflictException(
                $"Washing machine with this serial numer already exists.");
        foreach (var ap in dto.AvailablePrograms)
        {
            if (!await _context.WashPrograms.AnyAsync(p => p.Name == ap.ProgramName))
                throw new NotFoundException($"Program Name not found.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var washingMachine = new WashingMachine
            {
                MaxWeight = dto.WashingMachine.MaxWeight,
                SerialNumber = dto.WashingMachine.SerialNumber
            };
            _context.WashingMachines.Add(washingMachine);
            await _context.SaveChangesAsync();

            var createdPrograms = new List<CreatedAvailableProgramDto>();

            foreach (var ap in dto.AvailablePrograms)
            {
                var program = await _context.WashPrograms.FirstAsync(p => p.Name == ap.ProgramName);
                var availableProgram = new AvailableProgram
                {
                    WashingMachineId = washingMachine.WashingMachineId,
                    ProgramId = program.ProgramId,
                    Price = ap.Price
                };
                _context.AvailablePrograms.Add(availableProgram);
                await _context.SaveChangesAsync();

                createdPrograms.Add(new CreatedAvailableProgramDto
                {
                    AvailableProgramId = availableProgram.AvailableProgramId,
                    ProgramName = program.Name,
                    Price = availableProgram.Price
                });
            }

            await transaction.CommitAsync();

            return new CreateWashingMachineResponseDto
            {
                WashingMachineId = washingMachine.WashingMachineId,
                MaxWeight = washingMachine.MaxWeight,
                SerialNumber = washingMachine.SerialNumber,
                AvailablePrograms = createdPrograms
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}