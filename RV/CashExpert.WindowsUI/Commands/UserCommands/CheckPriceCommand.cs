using CashExpert.CommonUI.Controllers;
using CashExpert.Core;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 2:31:44 PM
    public class CheckPriceCommand : UserCommandBase
    {
        public override void Execute()
        {
            using (PriceCheckerController frm = Kernel.DependencyResolver.GetObject(typeof(PriceCheckerController)) as PriceCheckerController)
                frm.ShowView();
        }
    }
}
