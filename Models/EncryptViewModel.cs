using System.ComponentModel.DataAnnotations;

namespace CreditCardEncryption.Models
{
    public class EncryptViewModel
    {
        [Required(ErrorMessage = "Creditcardnummer is verplicht.")]
        [RegularExpression(@"^\d{13,19}$", ErrorMessage = "Creditcardnummer moet 13 tot 19 cijfers bevatten.")]
        [Display(Name = "Creditcardnummer")]
        public string? CreditCardNumber { get; set; }

        [Display(Name = "Versleuteld creditcardnummer")]
        public string? EncryptedResult { get; set; }

        [Display(Name = "Ontsleuteld creditcardnummer")]
        public string? DecryptedResult { get; set; }
    }
}
