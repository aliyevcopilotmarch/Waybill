using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.ExtensionsAndHelpers;
using System;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 2:57:27 PM
    public class AddProductCommand : InvoiceCommandBase
    {
        public override bool Execute(Invoice x)
        {
            if (x == null) throw new ArgumentNullException();

            ProductListController c = Kernel.DependencyResolver.GetObject(typeof(ProductListController)) as ProductListController;
            Product p = c.GetProduct();            

            if (p == null) return false;

            if (p.IsWeight() && !Program.CurrentUser.GetPermission(x.Type).CanAddWeightProduct)
            {

                //Warning("Sizin əl ilə çəki məhsulu əlavə etməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                Warning("თქვენ არ გაქვთ უფლება საქონლის ქვითარში დამტება. გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {
                    var user = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (user == null) return false;
                    if(!user.GetPermission(x.Type).CanAddWeightProduct)
                    {
                        Warning("Hüququnuz yoxdur");
                        return false;
                    }
                }
            }

            if (p.IsCount() && !Program.CurrentUser.GetPermission(x.Type).CanAddCountProduct)
            {

                //Warning("Sizin əl ilə sayı məhsulu əlavə etməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                Warning("თქვენ არ გაქვთ უფლება მექანიკურად რაოდენობის დამატება.გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {
                    var user = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (user == null) return false;
                    if (!user.GetPermission(x.Type).CanAddCountProduct)
                    {
                        Warning("Hüququnuz yoxdur");
                        return false;
                    }
                }
            }

            decimal? q = null;
            using (DecimalInputController frm = Kernel.DependencyResolver.GetObject(typeof(DecimalInputController)) as DecimalInputController)
            {
                //q = frm.ShowView(p.IsWeight() ? 3 : 0, 1, "Miqdar daxil edin");
                q = frm.ShowView(p.IsWeight() ? 3 : 0, 1, "რაოდენობის დამატება");

            }
            if (q == null) return false;

            InvoiceDetail det = InvoiceDetail.Create(x, p);
            det.Quantity = q.Value;
            x.Details.Add(det);
            return true;
        }
    }
}
