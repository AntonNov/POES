using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VoltageRegulatorApp.Models;

public class LinearRegulator
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название модели обязательно")]
    [StringLength(100)]
    [Display(Name = "Название модели")]
    public string RegulatorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выходное напряжение обязательно")]
    [Range(1.2, 24.0, ErrorMessage = "Выходное напряжение должно быть от 1.2 до 24.0 В")]
    [Display(Name = "Выходное напряжение, В")]
    public decimal OutputVoltage { get; set; }

    [Required(ErrorMessage = "Максимальный выходной ток обязателен")]
    [Range(0.1, 5.0, ErrorMessage = "Максимальный выходной ток должен быть от 0.1 до 5.0 А")]
    [Display(Name = "Макс. выходной ток, А")]
    public decimal MaxOutputCurrent { get; set; }

    [Required(ErrorMessage = "Падение напряжения обязательно")]
    [Range(0.2, 2.0, ErrorMessage = "Падение напряжения должно быть от 0.2 до 2.0 В")]
    [Display(Name = "Падение напряжения, В")]
    public decimal DropoutVoltage { get; set; }

    [Required(ErrorMessage = "Минимальное входное напряжение обязательно")]
    [Range(3.0, 36.0, ErrorMessage = "Минимальное входное напряжение должно быть от 3.0 до 36.0 В")]
    [Display(Name = "Мин. входное напряжение, В")]
    public decimal InputVoltageMin { get; set; }

    [Required(ErrorMessage = "Максимальное входное напряжение обязательно")]
    [Range(3.0, 36.0, ErrorMessage = "Максимальное входное напряжение должно быть от 3.0 до 36.0 В")]
    [Display(Name = "Макс. входное напряжение, В")]
    public decimal InputVoltageMax { get; set; }

    [NotMapped]
    [Display(Name = "КПД, %")]
    public decimal Efficiency => OutputVoltage / ((InputVoltageMin + InputVoltageMax) / 2) * 100;
}
