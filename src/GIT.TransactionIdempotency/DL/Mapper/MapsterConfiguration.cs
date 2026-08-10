//#if (IsSVC && !IsClean)
using GIT.TransactionIdempotency.DL.DTO.Transactions;
using GIT.TransactionIdempotency.DL.Entities.TranIdempotency;
using GIT.TransactionIdempotency.Helpers.Utils;
//#endif   
using Mapster;

namespace GIT.TransactionIdempotency.DL.Mapper
{
    public class MapsterConfiguration
    {
        public static void RegisterMappings()
        {
            //#if (IsSVC && !IsClean)
            // Add mapping between an entity and DTO
            #region Dummy Transactions table mappings

            // DummyTransaction => GetTransactionsResponseDTO
            TypeAdapterConfig<DummyTransaction, GetTransactionsResponseDTO>
                .NewConfig()
                .Map(dest => dest.Partija, src => src.Account)
                .Map(dest => dest.Iznos, src => src.Amount)
                .Map(dest => dest.Opis, src => src.Description)
                .Map(dest => dest.BrDokum, src => src.ProbisTransactionID)
                .Map(dest => dest.T24BrDokum, src => src.FundsTransferID)
                .Map(dest => dest.VrstaTransakcije, src => TransactionHelpers.ToRBBHTransactionCode(src.PaymentType))
                .Map(dest => dest.DatumTransakcije, src => DateHelpers.ToBADateFormat(src.TransactionDate));


            // CreateTransactionDTO => DummyTransaction
            TypeAdapterConfig<CreateTransactionDTO, DummyTransaction>
                .NewConfig()
                .Map(dest => dest.Account, src => src.Partija)
                .Map(dest => dest.Amount, src => src.Iznos)
                .Map(dest => dest.Description, src => src.Opis)
                .Map(dest => dest.ProbisTransactionID, src => src.BrDokum)
                .Map(dest => dest.FundsTransferID, src => src.T24BrDokum)
                .Map(dest => dest.PaymentType, src => src.VrstaTransakcije)
                .Map(dest => dest.TransactionDate, _ => DateTime.Now);

            #endregion
            //#endif   
        }
    }
}
