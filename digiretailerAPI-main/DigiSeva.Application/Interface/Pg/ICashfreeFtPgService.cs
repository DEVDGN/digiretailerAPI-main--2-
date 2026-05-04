using DigiSeva.Domain.Models.Pg.Cashfree;
using DigiSeva.Domain.Models.Pg.Internal;

namespace DigiSeva.Application.Interface.Pg;

public interface ICashfreeFtPgService
{
    Task<ApiClientResponse> InitiatePayment(CashfreeInitiatePaymentRequest request);
}
