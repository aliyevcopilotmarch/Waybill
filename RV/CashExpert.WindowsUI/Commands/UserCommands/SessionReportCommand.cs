using CashExpert.CommonUI.Controllers;
using CashExpert.Core;
using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/21/2018 5:07:07 PM
    public class SessionReportCommand : UserCommandBase
    {
        public override void Execute()
        {
            if(!GeneralSettings.Get().AdminPassword.IsEmpty())
            using (StringInputController frm = Kernel.DependencyResolver.GetObject(typeof(StringInputController)) as StringInputController)
            {
                var rs = frm.GetString("Admin parolunu daxil edin", null, true, true);
                if (rs.IsEmpty()) return;
                if (rs != GeneralSettings.Get().AdminPassword)
                {
                    Warning("Parol düzgün deyil");
                    return;
                }
            }

            using (SessionReportController xx = (SessionReportController)Kernel.DependencyResolver.GetObject(typeof(SessionReportController)))
                xx.ShowReport(Program.CurrentUser);
        }
    }
}
