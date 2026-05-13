namespace Zad7.DTOs.Responses;


public record ManufacturerResponse
(
    int Id,
    string Abbreviation,
    string FullName,
    DateOnly FoundationDate
);