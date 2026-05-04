namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public enum CashfreeTxnStatus
    {
        SUCCESS,
        FAILED,
        NOT_ATTEMPTED,
        PENDING,
        FLAGGED,
        CANCELLED,
        VOID,
        USER_DROPPED
    }
}
