using Microsoft.EntityFrameworkCore;
using Zad7.DTOs.Requests;
using Zad7.DTOs.Responses;
using Zad7.Exceptions;
using Zad7.Infrastructure;
using Zad7.Models;

namespace Zad7.Services;

public class PCService(DatabaseContext context) : IPCService
{
    public async Task<IEnumerable<PCResponse>> GetAllPCsAsync(CancellationToken cancellationToken)
    {
        return await context.PCs
            .Select(pc => new PCResponse
            (
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<PCDetailsResponse> GetPCDetailsAsync(int idArg, CancellationToken cancellationToken)
    {
        return await context.PCs
            .Where(pc => pc.Id == idArg)
            .Select(pc => new PCDetailsResponse
            (
                pc.Id,
                pc.Name,
                pc.Weight,
                pc.Warranty,
                pc.CreatedAt,
                pc.Stock,
                pc.PCComponents.Select(pcc => new PCComponentDetailResponse // ma swoj select bo to lista []
                (
                    pcc.Amount,
                    new ComponentDetailResponse
                    (
                        pcc.Component.Code,
                        pcc.Component.Name,
                        pcc.Component.Description,
                        new ManufacturerResponse
                        (
                            pcc.Component.ComponentManufacturer.Id,
                            pcc.Component.ComponentManufacturer.Abbreviation,
                            pcc.Component.ComponentManufacturer.FullName,
                            pcc.Component.ComponentManufacturer.FoundationDate
                        ),
                        new ComponentTypeResponse
                        (
                            pcc.Component.ComponentType.Id,
                            pcc.Component.ComponentType.Abbreviation,
                            pcc.Component.ComponentType.Name
                        )
                    )
                ))
            )).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"PC with ID ({idArg}) not found.");
    }

    public async Task<PCResponse> CreatePCAsync(CreatePCRequest dtoArg, CancellationToken  cancellationToken)
    {
        var newPC = new PC
        {
            Name = dtoArg.Name,
            Weight = dtoArg.Weight,
            Warranty = dtoArg.Warranty,
            CreatedAt = dtoArg.CreatedAt,
            Stock = dtoArg.Stock
        };
        
        context.PCs.Add(newPC);
        await context.SaveChangesAsync(cancellationToken);

        return new PCResponse
        (
            newPC.Id,
            newPC.Name,
            newPC.Weight,
            newPC.Warranty,
            newPC.CreatedAt,
            newPC.Stock
        );
    }

    public async Task UpdatePCAsync(int idArg, UpdatePCRequest dtoArg, CancellationToken cancellationToken)
    {
        int affectedRows = await context.PCs
            .Where(pc => pc.Id == idArg)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.Name, dtoArg.Name)
                    .SetProperty(p => p.Weight, dtoArg.Weight)
                    .SetProperty(p => p.Warranty, dtoArg.Warranty)
                    .SetProperty(p => p.CreatedAt, dtoArg.CreatedAt)
                    .SetProperty(p => p.Stock, dtoArg.Stock),
                cancellationToken
            );

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id {idArg} not found");
        }
    }   

    public async Task DeletePcAsync(int idArg, CancellationToken cancellationToken)
    {
        int affectedRows = await context.PCs
            .Where(pc => pc.Id == idArg)
            .ExecuteDeleteAsync(cancellationToken);
    
        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with ID ({idArg}) not  found.");
        }
    }
}