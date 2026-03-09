using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        public int MovieId { get; set; }

        public Movie Movie { get; set; }

        public string UserId { get; set; }

        [Range(0, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string ReviewText { get; set; }

        public bool IsPublished { get; set; }
    }
}
