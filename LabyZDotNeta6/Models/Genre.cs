using System.ComponentModel.DataAnnotations;

namespace LabyZDotNeta6.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
