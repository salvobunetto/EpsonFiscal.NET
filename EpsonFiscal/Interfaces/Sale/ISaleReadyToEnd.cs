using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpsonFiscal.Interfaces.Sale
{
    internal interface ISaleReadyToEnd
    {
        ISaleReadyToEnd AddCashPayment(decimal amountEuro, int index = 0, string description = "PAGAMENTO CONTANTI");
        ISaleReadyToEnd AddCardPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO ELETTRONICO");
        ISaleReadyToEnd AddTicketPayment(decimal amountEuro, int index = 1, string description = "PAGAMENTO TICKET");

        ISaleWithExtras WithExtras();
        string End(int? operatorId = null);
    }
}
