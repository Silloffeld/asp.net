using System.ComponentModel.DataAnnotations;

namespace CreditCardEncryption.Models
{
    public class Person
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Voornaam is verplicht.")]
        [StringLength(100)]
        [Display(Name = "Voornaam")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Achternaam is verplicht.")]
        [StringLength(100)]
        [Display(Name = "Achternaam")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mailadres is verplicht.")]
        [EmailAddress(ErrorMessage = "Ongeldig e-mailadres.")]
        [StringLength(200)]
        [Display(Name = "E-mailadres")]
        public string Email { get; set; } = string.Empty;

        // Stored as AES-encrypted Base64 string
        [Required(ErrorMessage = "Creditcardnummer is verplicht.")]
        [Display(Name = "Creditcardnummer (versleuteld)")]
        public string EncryptedCreditCardNumber { get; set; } = string.Empty;

        [Display(Name = "Aangemaakt op")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
