public interface ISaleWithPayments
{
    ISaleWithPayments AddCashPayment(decimal amountEuro, int index = 0, string description = "PAGAMENTO CONTANTI");
    ISaleWithPayments AddCardPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO ELETTRONICO");
    ISaleWithPayments AddTicketPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO TICKET");

    ISaleWithExtras WithExtras();
    string End(int? operatorId = null);  
}