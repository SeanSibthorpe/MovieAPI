
namespace MovieAPI.DTOs
{
    public class MovieDetailDTO
    {

        public required MovieDTO Movie { get; set; }

        public string? Synopsis { get; set; }
        public required string Language { get; set; }

        public decimal? Budget { get; set; }

        public required List<ActorDTO> Actors { get; set; }

        public required List <ReviewDTO> Reviews { get; set; }

    }
}
