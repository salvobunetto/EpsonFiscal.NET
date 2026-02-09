using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpsonFiscal.Interfaces.Sale
{
    public interface ISaleWithItems
    {
        ISaleWithItems AddItem(string description, decimal unitPrice, decimal quantity = 1m, int department = 1, int? operatorId = null);
        ISaleWithItems AddDiscount(string description, decimal amount, int department = 1, int? operatorId = null);

        ISaleWithPayments AddCashPayment(decimal amountEuro, int index = 0, string description = "PAGAMENTO CONTANTI");
        ISaleWithPayments AddCardPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO ELETTRONICO");
        ISaleWithPayments AddTicketPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO TICKET");
    }
}
