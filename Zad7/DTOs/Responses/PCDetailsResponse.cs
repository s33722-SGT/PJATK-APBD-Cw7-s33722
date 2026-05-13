namespace Zad7.DTOs.Responses;


public record PCDetailsResponse
(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<PCComponentDetailResponse> Components
);