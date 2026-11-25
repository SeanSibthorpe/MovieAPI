namespace MovieAPI.Models
{
    public class Movie
    {

        public int Id { get; private set; }
        public required string Title { get; set; }

        public required int Year { get; set; }
        public required string Genre { get; set; }

        public required int Duration { get; set; }

        public MovieDetails MovieDetails { get; set; } = null!;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public ICollection<Actor> Actors { get; set; } = new List<Actor>();

    }
}
