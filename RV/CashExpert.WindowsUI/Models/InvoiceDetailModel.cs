using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Properties;
using System.Drawing;

namespace CashExpert.WindowsUI.Models
{
    //Created by Tamerlan Rustambeyli, 5/11/2018 5:39:08 PM
    public class InvoiceDetailModel
    {
        public InvoiceDetail Detail { get; private set; }

        public InvoiceDetailModel(InvoiceDetail detail)
        {
            Detail = detail;
        }

        public Image StateIndicator
        {
            get
            { 
                if (Detail.IsDeleted) return Resources.icon_close;
                if (Detail.IsGift) return Resources.icon_heart;
                return Resources.icon_ok;
            }
        }
    }
}
