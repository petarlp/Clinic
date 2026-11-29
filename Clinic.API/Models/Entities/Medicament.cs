using System.ComponentModel.DataAnnotations;

namespace Clinic.API.Models.Entities;

public class Medicament
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
}
