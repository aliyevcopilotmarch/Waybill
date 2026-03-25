using CashExpert.CommonUI.Controllers;
using CashExpert.CommonUI.Views;
using CashExpert.Core;
using CashExpert.WindowsUI.Forms;
using System;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 5:43:30 PM
    public class ShowSettingsCommand : UserCommandBase
    {
        IConfigurationChangeListener listener;
        public ShowSettingsCommand(IConfigurationChangeListener configurationChangeListener)
        {
            listener = configurationChangeListener;
        }
        public override void Execute()
        {
            using (StringInputController frm = Kernel.DependencyResolver.GetObject(typeof(StringInputController)) as StringInputController)
            {
                //var rs = frm.GetString("Parolu daxil edin", null, true, true);
                var rs = frm.GetString("შეიყვანეთ თქვენი პაროლი", null, true, true);
                if (rs.IsEmpty()) return;
                if (rs != "tomu7788")
                {
                    //Warning("Parol düzgün deyil");
                    Warning("პაროლი არ არის სათანადოდ შედგენილი");
                    return;
                }

                using (FormSettings xx = new FormSettings())
                {
                    xx.ShowDialog();
                    listener?.ApplySettings();
                }
            }      
        }
    }
}
