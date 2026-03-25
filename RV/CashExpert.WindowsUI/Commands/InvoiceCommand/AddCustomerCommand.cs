using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.HelpersAndExtensions;
using System;

namespace CashExpert.WindowsUI.Commands.InvoiceCommand
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 10:51:25 AM
    public class AddCustomerCommand : InvoiceCommandBase
    {
        IUnitOfWork db;
        public AddCustomerCommand(IUnitOfWork db)
        {
            this.db = db;
        }

        public override bool Execute(Invoice x)
        {
            User u = null;
            if (!Program.CurrentUser.GetPermission(x.Type).CanAcceptDiscountCard)
                using (AuthenticationController frm = Kernel.DependencyResolver.GetObject(typeof(AuthenticationController)) as AuthenticationController)
                {

                    //Warning("Sizin sənədə müştəri əlavə etməyə hüququnuz yoxdur. Lütfən, səlahiyyəti olan şəxs identifikasiyadan keçsin.");
                    Warning("თქვენ არ გაქვთ უფლება დაამატოთ კლიენტი საბუთში.გთხოვთ, უფლების მქონე პირმა გაიაროს იდენტიპიკაცია");

                    u = frm.GetUser(Config.SettingsGeneral.AuthenticationMode);
                    if (u == null) return false;
                    if (!u.GetPermission(x.Type).CanAcceptDiscountCard)
                    {
                        Warning("Hüququnuz yoxdur!");
                        return false;
                    }
                }
            using (StringInputController frm = Kernel.DependencyResolver.GetObject(typeof(StringInputController)) as StringInputController)
            {
                //var s = frm.GetString("Kart nömrəsini daxil edin", null, false);
                var s = frm.GetString("ბარათის ნომერი დაამატეთ", null, false);

                if (s.IsEmpty()) return false;
                Customer customer = db.CustomerRepository.FindByCardNumber(s);

                //if (customer == null) { Warning("Müştəri tapılmadı!"); return false; }
                if (customer == null) { Warning("მყიდველი არ მოიძებნება"); return false; }

                x.Customer = customer;

                LogHelper.WriteLog(LogTypes.Action, $"{x.Barcode} barkodlu {x.Name} sənədinə {customer.BonusCardNumber} kart nömrəli müştəri ({customer.FullName}) əlavə edildi. " + (u != null ? $"{u.Fullname} adlı istifadəçi bu əməliyyata icazə verdi" : ""));

                return true;
            }
        }
    }
}
