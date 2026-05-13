namespace Zad7.DTOs.Responses;


public record PCComponentDetailResponse
(
    int Amount,
    ComponentDetailResponse Component
);