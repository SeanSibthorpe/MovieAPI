using Microsoft.AspNetCore.Mvc.Razor;

namespace MovieAPI.Models
{
    public class MovieDetails
    {
        public int Id { get; private set; }
        public required string Synopsis { get; set; }
        public required string Language {  get; set; }
        public required decimal Budget {  get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;
    }
}
