using System.ComponentModel.DataAnnotations;

namespace LabyZDotNeta5.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; init; }    
        public required string Title { get; set; }
        [UIHint("LongText")]
        public string? Description { get; set; }
        [UIHint("Stars")]
        public int Rating { get; set; }
        [UIHint("Trailer")]
        public required string TrailerLink { get; set; }

    }
}
