using System.ComponentModel;

namespace LabyZDotNeta3.Models
{
    public class Contact
    {
        [DisplayName("Identyfikator")]
        public int Id { get; set; }

        [DisplayName("Imię")]
        public required string Name { get; set; }
        [DisplayName("Nazwisko")]
        public required string Surname { get; set; }
        [DisplayName("Adres e-mail")]
        public required string Email { get; set; }

        [DisplayName("Numer telefonu")]
        public required string PhoneNumber { get; set; }

        [DisplayName("Miasto")]
        public required string City { get; set; }
        
    }
}
