using CashExpert.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashExpert.WindowsUI.Tax
{
    public interface BaseOperations
    {
        void Sale(Invoice invoice);
        void Return(Invoice invoice);
        void ZReport();

        void InitShift();
    }
}
