
using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicFestivalManagement.Data.Models
{
    // Performer inherits common information from Person.
    public class Performer : Person
    {
        private decimal _fee;

        // Stores the music genres of the performer.
        private readonly List<string> _genres = new();

        public decimal Fee
        {
            get => _fee;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException(
                        "Fee cannot be negative.");
                }

                _fee = value;
            }
        }

        // Prevents external code from directly modifying the list.
        public IReadOnlyList<string> Genres => _genres.AsReadOnly();

        // Identifies this person as a Performer.
        public override string Role => "Performer";

        // Adds a genre after validating the input.
        public void AddGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                throw new ArgumentException(
                    "Genre cannot be empty.");
            }

            string newGenre = genre.Trim();

            if (_genres.Any(g =>
                string.Equals(g, newGenre,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "This genre already exists.");
            }

            _genres.Add(newGenre);
        }

        // Demonstrates polymorphism by overriding GetDetails.
        public override string GetDetails()
        {
            return $"{base.GetDetails()} | " +
                   $"Fee: {Fee:0.00} | " +
                   $"Genres: {string.Join(", ", _genres)}";
        }
    }
}
