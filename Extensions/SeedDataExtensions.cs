using MovieAPI.Data;
using MovieAPI.Models;

namespace MovieAPI.Extensions
{
    public static class SeedDataExtensions
    {
        public static void SeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            //Seed data here

            if (context.Movies.Any()) //Seeda bara om databasen är tom
            {
                return;
            }

            var actors = new List<Actor>
            {
                new Actor {Name ="Harrison Ford", BirthYear = 1942 },
                new Actor {Name ="Carrie Fisher", BirthYear = 1956 },
                new Actor {Name ="Mark Hamill", BirthYear = 1951 },

                new Actor {Name ="Elijah Wood", BirthYear = 1981 },
                new Actor {Name ="Ian McKellen", BirthYear = 1939 },
                new Actor {Name ="Viggo Mortensen", BirthYear = 1958 },
                new Actor {Name ="Orlando Bloom", BirthYear = 1977 },
                new Actor {Name ="John Rhys-Davies", BirthYear = 1944 },
                new Actor {Name ="Hugo Weaving", BirthYear = 1960 },
                new Actor {Name ="Cate Blanchett", BirthYear = 1969 },
                new Actor {Name ="Andy Serkis", BirthYear = 1964 },

                new Actor {Name ="Keanu Reeves", BirthYear = 1964 },
                new Actor {Name ="Laurence Fishburne", BirthYear = 1961 },
                new Actor {Name ="Carrie-Anne Moss", BirthYear = 1967 },

                new Actor {Name ="Martin Freeman", BirthYear = 1971 },
                new Actor {Name ="Richard Armitage", BirthYear = 1971 },

            };

            context.Actors.AddRange(actors);

            var aNewHope = new Movie
            {
                Title = "Star Wars: Episode IV - A New Hope",
                Year = 1977,
                Genre = "Sci-Fi",
                Duration = 121,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "Amid a galactic civil war, Rebel spies steal the architectural plans for the Death Star, " +
                    "the Galactic Empire’s moon‑sized superweapon capable of annihilating entire planets. " +
                    "Princess Leia Organa attempts to deliver these plans to the Rebel Alliance but is captured by Darth Vader. " +
                    "Before her capture, she hides the plans inside the droid R2‑D2, who escapes with C‑3PO to the desert planet Tatooine. ",
                    Language = "English",
                    Budget = 11000000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Mark Hamill"),
                    actors.First(a =>  a.Name == "Carrie Fisher"),
                    actors.First(a =>  a.Name == "Harrison Ford")
                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "John Doe",
                        Comment = "Cool movie with space lasers",
                        Rating = 5
                    }
                }
            };

            var theEmpireStrikesBack = new Movie
            {
                Title = "Star Wars: Episode V - The Empire Strikes Back",
                Year = 1980,
                Genre = "Sci-Fi",
                Duration = 124,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "After the destruction of the Death Star, the Rebels establish a new base on the icy planet Hoth. " +
                    "Imperial forces, led by Darth Vader, locate and assault the base, overwhelming the Rebels with AT‑AT walkers. " +
                    "Han Solo, Princess Leia, Chewbacca, and C‑3PO escape in the Millennium Falcon, but are soon pursued across the galaxy.",
                    Language = "English",
                    Budget = 30500000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Mark Hamill"),
                    actors.First(a =>  a.Name == "Carrie Fisher"),
                    actors.First(a =>  a.Name == "Harrison Ford")
                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "Jane Doe",
                        Comment = "Cool movie with space lasers two, electric boogaloo",
                        Rating = 4
                    }
                }
            };

            var returnOfTheJedi = new Movie
            {
                Title = "Star Wars: Episode VI - Return of The Jedi",
                Year = 1983,
                Genre = "Sci-Fi",
                Duration = 132,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "After rescuing Han Solo from Jabba the Hutt, the Rebel Alliance attempts to destroy the second Death Star " +
                    "while Luke struggles to help Darth Vader back from the dark side.",
                    Language = "English",
                    Budget = 37000000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Mark Hamill"),
                    actors.First(a =>  a.Name == "Carrie Fisher"),
                    actors.First(a =>  a.Name == "Harrison Ford")
                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "Leorge Gucas",
                        Comment = "The best movie ever made!",
                        Rating = 5
                    }
                }
            };

            var theFellowshipOfTheRing = new Movie
            {
                Title = "The Lord of the Rings: The Fellowship of the Ring",
                Year = 2001,
                Genre = "Fantasy",
                Duration = 178,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "In the Second Age of Middle-earth, the lords of Elves, Dwarves, and Men each receive Rings of Power. " +
                    "Unbeknownst to them, the Dark Lord Sauron forges the One Ring, imbuing it with his power to control the other Rings and conquer Middle-earth. " +
                    "An alliance of Men and Elves battles Sauron's forces in Mordor. " +
                    "Isildur of Gondor severs Sauron's finger, vanquishing him and returning him to spirit form, marking the beginning of the Third Age. " +
                    "The Ring corrupts Isildur, who takes it and is later killed by Orcs. " +
                    "The Ring is lost in a river for 2,500 years until Gollum finds it and possesses it for five centuries, " +
                    "until it abandons him and a hobbit named Bilbo Baggins finds it.",
                    Language = "English",
                    Budget = 93000000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Elijah Wood"),
                    actors.First(a =>  a.Name == "Ian McKellen"),
                    actors.First(a =>  a.Name == "Viggo Mortensen"),
                    actors.First(a =>  a.Name == "Orlando Bloom"),
                    actors.First(a =>  a.Name == "John Rhys-Davies"),
                    actors.First(a =>  a.Name == "Cate Blanchett"),
                    actors.First(a =>  a.Name == "Hugo Weaving")

                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "John Doe",
                        Comment = "Cool movie with swords and wizards.",
                        Rating = 5
                    }
                }
            };

            var theMatrix = new Movie
            {
                Title = "The Matrix",
                Year = 1999,
                Genre = "Sci-Fi",
                Duration = 136,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "In an unnamed city in 1999, Thomas Anderson, a computer programmer known as 'Neo' in hacking circles, " +
                    "investigates the mystery of the 'Matrix', bringing him to the attention of hacker Trinity. " +
                    "She tells him that Morpheus can answer Neo's questions. At his workplace, Neo is pursued by Agents led by Agent Smith, " +
                    "while Morpheus, able to somehow observe their movements, guides him by phone, but Neo ultimately surrenders",
                    Language = "English",
                    Budget = 63000000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Keanu Reeves"),
                    actors.First(a =>  a.Name == "Laurence Fishburne"),
                    actors.First(a =>  a.Name == "Carrie-Anne Moss"),
                    actors.First(a =>  a.Name == "Hugo Weaving"),

                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "Leorge Gucas",
                        Comment = "The best movie ever made!",
                        Rating = 5
                    }
                }
            };

            var theHobbit = new Movie
            {
                Title = "The Hobbit: An Unexpected Journey",
                Year = 2012,
                Genre = "Fantasy",
                Duration = 169,

                MovieDetails = new MovieDetails
                {
                    Synopsis = "Before his 111th birthday, the Hobbit Bilbo Baggins writes a story of his adventure for his nephew, Frodo.",
                    Language = "English",
                    Budget = 260000000
                },

                Actors = new List<Actor>
                {
                    actors.First(a =>  a.Name == "Martin Freeman"),
                    actors.First(a =>  a.Name == "Richard Armitage"),
                    actors.First(a =>  a.Name == "Hugo Weaving"),
                    actors.First(a =>  a.Name == "Ian McKellen"),
                    actors.First(a =>  a.Name == "Cate Blanchett"),
                    actors.First(a =>  a.Name == "Andy Serkis"),
                    actors.First(a =>  a.Name == "Elijah Wood")

                },

                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "Leorge Gucas",
                        Comment = "The best movie ever made!",
                        Rating = 5
                    }
                }
            };

            var movies = new List<Movie>
            {
                aNewHope,
                theEmpireStrikesBack,
                returnOfTheJedi,
                theFellowshipOfTheRing,
                theMatrix,
                theHobbit
            };

            context.Movies.AddRange(movies);

            context.SaveChanges();
        }
    }
}
