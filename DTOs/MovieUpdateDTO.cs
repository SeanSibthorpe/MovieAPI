using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs
{
    public class MovieUpdateDTO
    {
        [Required]
        [Range(1900, 2100)]
        public required int Year { get; set; }

        [Required]
        [Range(1, 999)]
        public required int Duration { get; set; }


        [Required]
        [StringLength(100, MinimumLength = 1)]
        public required string Title { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 1)]
        public required string Genre { get; set; }

        [StringLength(2000, MinimumLength = 1)]
        public string? Synopsis { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 1)]
        public required string Language { get; set; }

        [Range(0, int.MaxValue)]
        public decimal? Budget { get; set; }
    }
}
