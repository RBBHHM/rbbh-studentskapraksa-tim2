namespace GIT.TransactionIdempotency.DL.DTO.Transactions
{
    public class GetTransactionsResponseDTO
    {
        public int ID { get; set; }
        public string Partija { get; set; }
        public string VrstaTransakcije { get; set; }
        public decimal? Iznos { get; set; }
        public string Opis { get; set; }
        public string BrDokum { get; set; }
        public string T24BrDokum { get; set; }
        public string? DatumTransakcije { get; set; }
    }
}
