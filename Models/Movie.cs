using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Synopsis { get; set; }

        [Display(Name = "Runtime Hours")]
        public int RuntimeHours { get; set; }

        [Display(Name = "Runtime Minutes")]
        public int RuntimeMinutes { get; set; }

        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        public int RatingId { get; set; }

        public Rating Rating { get; set; }

        public string PosterPath { get; set; }

        public ICollection<MovieGenre> MovieGenres { get; set; }

        public ICollection<Review> Reviews { get; set; }
    }
}