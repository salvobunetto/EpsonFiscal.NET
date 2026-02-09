namespace EpsonFiscal.Interfaces.Refund;

public interface IRefundReadyToEnd
{
    IRefundReadyToEnd AddCashRefund(decimal amountEuro, int index = 0, string description = "Payment refunded");
    IRefundReadyToEnd AddCardRefund(decimal amountEuro, int index = 1, string description = "Payment refunded");
    IRefundReadyToEnd AddTicketRefund(decimal amountEuro, int index = 1, string description = "Payment refunded");

    string End(int? operatorId = null);
}
