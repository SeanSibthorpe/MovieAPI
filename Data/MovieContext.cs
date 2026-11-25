using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;

namespace MovieAPI.Data

{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieDetails> MovieDetails{  get; set; } 
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Actor> Actors {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>().HasOne(m => m.MovieDetails).WithOne(md => md.Movie).HasForeignKey<MovieDetails>(md => md.MovieId);
        }
    }
}
