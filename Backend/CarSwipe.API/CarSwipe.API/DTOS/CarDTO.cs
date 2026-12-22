using System.ComponentModel.DataAnnotations;
namespace CarSwipe.API.DTOS
{
    public class CarDTO
    {
        [Required]
        [MaxLength(50)]
        public string? Marka { get; set; } = string.Empty;
        [Required]
        [MaxLength(80)]
        public string? Model { get; set; } = string.Empty;
        [Required]
        [Range(1900, 2100, ErrorMessage = "Hibás évjárat")]
        public int Evjarat { get; set; }
        [Required]
        [Range(0, 2000000, ErrorMessage = "Hibás futásteljesítmény")]
        public int Futasteljesitmeny { get; set; }
        [Required]
        [MaxLength(20)]
        public string? Uzemanyag { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string? Valto { get; set; } = string.Empty;
        [Required]
        [MaxLength(30)]
        public string? Karosszeria { get; set; } = string.Empty;
        [Required]
        [Range(1, 2000, ErrorMessage = "Hibás teljesítmény")]
        public int Teljesitmeny { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Hibás ár")]
        public int Ar { get; set; }
        public string? Leiras { get; set; } = string.Empty;
    }
}
