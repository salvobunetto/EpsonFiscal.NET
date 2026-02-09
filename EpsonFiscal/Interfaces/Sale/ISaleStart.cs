using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpsonFiscal.Interfaces.Sale
{
    public interface ISaleStart
    {
        ISaleWithItems AddItem(string description, decimal unitPrice, decimal quantity = 1m, int department = 1, int? operatorId = null);
    }
}
