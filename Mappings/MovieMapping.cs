using MovieAPI.DTOs;
using MovieAPI.Models;

namespace MovieAPI.Mappings
{
    public static class MovieMapping
    {

        public static Movie ToEntity(MovieCreateDTO mdto)
        {
            var movie = new Movie
            {
                Title = mdto.Title,
                Year = mdto.Year,
                Genre = mdto.Genre,
                Duration = mdto.Duration,
                MovieDetails = new MovieDetails
                {
                    Language = mdto.Language,
                    Synopsis = mdto.Synopsis,
                    Budget = mdto.Budget,

                }
            };

            return movie;
        }

        public static Actor ToEntity(ActorCreateDTO adto)
        {
            var actor = new Actor
            {
                Name = adto.Name,
                BirthYear = adto.BirthYear
            };

            return actor;
        }

        public static Review ToEntity(ReviewDTO rdto, int movieId)
        {
            var review = new Review
            {
                Comment = rdto.Comment,
                ReviewerName = rdto.ReviewerName,
                Rating = rdto.Rating,
                MovieId = movieId
            };

            return review;
        }

        public static MovieDTO ToMovieDTO(Movie movie)
        {
            var movieDTO = new MovieDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration,                

            };

            return movieDTO;
        }

        public static ActorDTO ToActorDTO(Actor actor)
        {
            var actorDTO = new ActorDTO
            {
                Name = actor.Name,
                BirthYear = actor.BirthYear,
                Id = actor.Id,
            };

            return actorDTO;
        }

        public static ReviewDTO ToReviewDTO(Review review)
        {
            var reviewDTO = new ReviewDTO
            {
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating,
                Id = review.Id
            };

            return reviewDTO;
        }

        public static MovieDetailDTO ToMovieDetailDTO(Movie movie)
        {


            var movieDetailDTO = new MovieDetailDTO
            {
                Movie = ToMovieDTO(movie),
                Language = movie.MovieDetails.Language,
                Synopsis = movie.MovieDetails.Synopsis,
                Budget = movie.MovieDetails.Budget,
                Reviews = movie.Reviews.Select(review => ToReviewDTO(review)).ToList(),
                Actors = movie.Actors.Select(actor => ToActorDTO(actor)).ToList()                
            };

            return movieDetailDTO;
        }

        public static void UpdateEntity(Movie movie, MovieUpdateDTO dto)
        {
            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Genre = dto.Genre;
            movie.Duration = dto.Duration;
            movie.MovieDetails.Budget = dto.Budget;
            movie.MovieDetails.Language = dto.Language;
            movie.MovieDetails.Synopsis = dto.Synopsis;
        }

        public static void UpdateEntity(Actor actor, ActorCreateDTO adto)
        {
            actor.Name = adto.Name;
            actor.BirthYear = adto.BirthYear;
        }
    }
}
