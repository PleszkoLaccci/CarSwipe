using System.ComponentModel.DataAnnotations;

namespace CarSwipe.API.DTOS
{
    public class SwipeDTO
    {
        [Required]
        public int? CarId { get; set; }

        [Required]
        public bool? Liked { get; set; }
    }
}