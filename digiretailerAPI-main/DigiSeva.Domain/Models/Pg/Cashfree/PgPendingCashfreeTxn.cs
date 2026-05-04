namespace DigiSeva.Domain.Models.Pg.Cashfree
{
    public class PgPendingCashfreeTxn
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int AgencyId { get; set; }
        public long TopupId { get; set; }
        public long PartnerId { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string TranRef { get; set; }
        public string OrderId { get; set; }
        public string Status { get; set; }
        public string StatusName { get; set; }
        public decimal Amount { get; set; }
        public decimal Charge { get; set; }
        public string Utr { get; set; }
        public string CardLast4 { get; set; }
        public string CardHolderName { get; set; }
        public string BankName { get; set; }
        public string CardType { get; set; }
        public string EmailMobile { get; set; }
        public string BankTranRef { get; set; }
        public string Description { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class CashfreePendingStatusResult
    {
        public PgPendingCashfreeTxn DbTransaction { get; set; }
        public CashfreeOrderPaymentItem? CashfreePayment { get; set; }
        public string ErrorMessage { get; set; }
    }
}
