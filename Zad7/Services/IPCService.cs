using Zad7.DTOs.Requests;
using Zad7.DTOs.Responses;

namespace Zad7.Services;

public interface IPCService
{
    Task<IEnumerable<PCResponse>> GetAllPCsAsync(CancellationToken cancellationToken);
    Task<PCDetailsResponse> GetPCDetailsAsync(int id, CancellationToken cancellationToken);
    Task<PCResponse> CreatePCAsync(CreatePCRequest request, CancellationToken cancellationToken);
    Task UpdatePCAsync(int id, UpdatePCRequest request, CancellationToken cancellationToken);
    Task DeletePcAsync(int id, CancellationToken cancellationToken);
}