namespace EpsonFiscal.Interfaces.Refund;

public interface IRefundWithLines
{
    IRefundWithLines AddRefundItem(
        string description,
        decimal unitPrice,
        decimal quantity = 1m,
        int department = 1,
        int? operatorId = null);

    IRefundWithLines AddDiscount(
        string description,
        decimal amount,
        int department = 1,
        int? operatorId = null);

    IRefundReadyToEnd AddCashRefund(decimal amountEuro, int index = 0, string description = "Payment refunded");
    IRefundReadyToEnd AddCardRefund(decimal amountEuro, int index = 1, string description = "Payment refunded");
    IRefundReadyToEnd AddTicketRefund(decimal amountEuro, int index = 1, string description = "Payment refunded");

    string End(int? operatorId = null);
}
