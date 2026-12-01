using System.ComponentModel.DataAnnotations;
namespace CarSwipe.API.DTOS
{
    public class CarDTO
    {
        [Required]
        public string? Marka { get; set; } = string.Empty;
        [Required]
        public string? Model { get; set; } = string.Empty;
        [Required]
        public int Evjarat { get; set; }
        [Required]
        public int Futasteljesitmeny { get; set; }
        [Required]
        public string? Uzemanyag { get; set; } = string.Empty;
        [Required]
        public string? Valto { get; set; } = string.Empty;
        [Required]
        public string? Karosszeria { get; set; } = string.Empty;
        [Required]
        public int Teljesitmeny { get; set; }
        [Required]
        public int Ar { get; set; }
        public string? Leiras { get; set; } = string.Empty;
    }
}
