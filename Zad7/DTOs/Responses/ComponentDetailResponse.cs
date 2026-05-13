namespace Zad7.DTOs.Responses;

public record ComponentDetailResponse
(
    string Code,
    string Name,
    string? Description,
    ManufacturerResponse Manufacturer,
    ComponentTypeResponse Type
);