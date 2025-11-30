using LabyZDotNeta6.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Lab6.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Tytu³ jest wymagany")]
        [MaxLength(100, ErrorMessage = "Maksymalna d³ugoœæ to 100 znaków")]
        public required string Title { get; set; }

        [UIHint("LongText")]
        [Required(ErrorMessage = "Opis jest wymagany")]
        public required string Description { get; set; }

        [UIHint("Stars")]
        [Range(1,5, ErrorMessage = "Ocena filmu musi byæ liczb¹ pomiêdzy 1 a 5")]
        public int Rating { get; set; }
        public string? TrailerLink { get; set; }
        [Required(ErrorMessage = "Wymagany jest gatunek filmu")]
        public required Genre Genre { get; set; }
    }
}
