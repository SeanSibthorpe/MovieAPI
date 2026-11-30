using System.ComponentModel.DataAnnotations;

namespace MovieAPI.DTOs
{
    public class ActorCreateDTO
    {

        [Required]
        [StringLength(50, MinimumLength = 1)]
        public required string Name { get; set; }

        [Required]
        [Range(1900, 2016)]
        public required int BirthYear { get; set; }

    }
}
