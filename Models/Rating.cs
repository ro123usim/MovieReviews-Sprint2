using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class Rating
    {
        public int RatingId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public List<Movie> Movies { get; set; }
    }
}