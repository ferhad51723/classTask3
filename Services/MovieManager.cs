using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System;
using Movie; 

namespace Services
{
    public class MovieManager
    {
        private const string FilePath = "Data/movie.json";

        public List<Movie.Movie> GetAllMovies()
        {
            if (!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "[]");
                return new List<Movie.Movie>(); 
            }

            try
            {
                string jsonString = File.ReadAllText(FilePath);
                
                return JsonSerializer.Deserialize<List<Movie.Movie>>(jsonString) ?? new List<Movie.Movie>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error reading JSON file: {ex.Message}");
                return new List<Movie.Movie>();
            }
        }

        private void SaveMovies(List<Movie.Movie> movies)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            string jsonString = JsonSerializer.Serialize(movies, options);
            
            File.WriteAllText(FilePath, jsonString);
        }
        public void Add(Movie.Movie movie)
        {
            List<Movie.Movie> movies = GetAllMovies();
            movies.Add(movie);
            
            SaveMovies(movies);
            Console.WriteLine($"Movie {movie.Title} added to collection.");
        }

        public void Show()
        {
            List<Movie.Movie> movies = GetAllMovies();

            if (movies.Count == 0)
            {
                Console.WriteLine("Your movie collection is currently empty.");
                return;
            }
            for (int i = 0; i < movies.Count; i++)
            {
                movies[i].DisplayInfo(); 
            }
        }
        
        public void UpdateWatchedStatus(string title, bool isWatched)
        {
            List<Movie.Movie> movies = GetAllMovies();
            
            Movie.Movie? movieToUpdate = movies.Find(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (movieToUpdate != null)
            {
                if (isWatched)
                {
                    movieToUpdate.MarkAsWatched();
                    Console.WriteLine($"Status for '{title}' updated to WATCHED.");
                }
                else
                {
                    movieToUpdate.MarkAsUnwatched();
                    Console.WriteLine($"Status for '{title}' updated to UNWATCHED.");
                }
                
                SaveMovies(movies); 
            }
            else
            {
                Console.WriteLine($"Error: Movie with title '{title}' not found.");
            }
        }
    }
}