using System;
using Media; 
using IPLayable; 
using Genres; 
using System.Text.Json.Serialization; 

namespace Movie
{
   public class Movie : Media.Media, IPLayable.Playable
    {
        public bool Watched { get; set; }
        public Genres.Genres Genre { get; set; }

        public Movie(string title, int year, Genres.Genres genre) : base(title, year) 
        {
            this.Genre = genre;
            this.Watched = false; 
        }


        public void MarkAsWatched()
        {
            this.Watched = true;
        }

        public void MarkAsUnwatched() 
        {
            this.Watched = false;
        }

        public void Play()
        {
            Console.WriteLine($"Playing {this.Title}..."); 
        }

        public void Stop()
        {
            Console.WriteLine($"{this.Title} stopped");
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine($"Title: {this.Title} ({this.Year})");
            Console.WriteLine($"Genre: {this.Genre}");
            Console.WriteLine($"Watched: {(this.Watched ? "Yes" : "No")}");
        }
    }
}