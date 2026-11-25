namespace MovieAPI.Models
{
    public class Actor
    {
        public int Id { get; private set; }
        public required string Name { get; set; }
        public int BirthYear { get; set; }

        public ICollection<Movie> Movies{ get; set; } = new List<Movie>();

    }
}
