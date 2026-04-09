using System.ComponentModel.DataAnnotations;

namespace CreditCardEncryption.Models
{
    public class PersonCreateViewModel
    {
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

        [Required(ErrorMessage = "Creditcardnummer is verplicht.")]
        [RegularExpression(@"^\d{13,19}$", ErrorMessage = "Creditcardnummer moet 13 tot 19 cijfers bevatten.")]
        [Display(Name = "Creditcardnummer")]
        public string CreditCardNumber { get; set; } = string.Empty;
    }
}
