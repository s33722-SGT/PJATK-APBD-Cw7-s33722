namespace Zad7.DTOs.Responses;


public record PCResponse
(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);