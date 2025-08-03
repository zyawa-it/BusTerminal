using System.ComponentModel.DataAnnotations;

namespace BusStation.Shared.DTOs.Buses;

public sealed record UpdateBusDto()
{
    [Required(ErrorMessage = "Укажите модель автобуса")]
    [StringLength(50, ErrorMessage = "Название модели слишком длинное")]
    public string Model { get; init; }
    
    [Required(ErrorMessage = "Укажите номер автобуса")]
    [RegularExpression(@"^[А-Я]\d{3}[А-Я]{2}$", 
        ErrorMessage = "Номер должен быть в формате А123БВ")]
    public string LicensePlate { get; init; }

    [MinLength(1, ErrorMessage = "Мест в автобусе не может быть меньше 1")]
    public int SeatCount { get; init; }
}