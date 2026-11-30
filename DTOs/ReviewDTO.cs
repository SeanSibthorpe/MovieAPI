using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs
{
    public class ReviewDTO
    {

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public required string ReviewerName { get; set; }
        
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public required string Comment { get; set; }
        
        [Required]
        [Range(1, 5)]
        public required int Rating { get; set; }

        public int Id { get; set; }
    }
}
