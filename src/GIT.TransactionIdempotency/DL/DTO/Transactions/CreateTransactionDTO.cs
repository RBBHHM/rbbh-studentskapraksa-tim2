using System.ComponentModel.DataAnnotations;

namespace GIT.TransactionIdempotency.DL.DTO.Transactions
{
    public class CreateTransactionDTO
    {
        [Required(ErrorMessage = "Partija je obavezna!")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Partija mora biti duga 11 karaktera!")]
        public string Partija { get; set; }

        [Required(ErrorMessage = "Tip transakcije je obavezan!")]
        [StringLength(3, ErrorMessage = "Tip transakcije mora imati 3 karaktera!")]
        public string VrstaTransakcije { get; set; }

        [Required(ErrorMessage = "Tip transakcije je obavezan!")]
        [Range(1, 1000, ErrorMessage = "Iznos mora biti izmedju 1 i 1000!" )]
        public decimal Iznos { get; set; }
        public string? Opis { get; set; }

        [Required(ErrorMessage = "Broj naloga je obavezan!")]
        public string BrDokum { get; set; }

        [Required(ErrorMessage = "Broj T24 naloga je obavezan!")]
        public string T24BrDokum { get; set; }
    }
}
