using System.ComponentModel.DataAnnotations;

namespace Zad7.DTOs.Requests;

public record CreatePCRequest
(
    [MaxLength(50)]
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock 
);