using System.ComponentModel.DataAnnotations;

namespace MovieAPI.Models
{
    public class Review
    {
        public int Id { get; private set; }

        public required string ReviewerName { get; set; }

        public required string Comment { get; set; }

        private int rating;

        [Range(1, 5)]
        public int Rating {
            get {  return rating; }
            set{
                if (value < 1 || value > 5)
                {
                    throw new ArgumentOutOfRangeException();
                }

                rating = value;
            }
        }

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;
    }
}
