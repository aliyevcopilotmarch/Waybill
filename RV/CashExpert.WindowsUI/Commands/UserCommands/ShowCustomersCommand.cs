using CashExpert.CommonUI.Controllers;
using CashExpert.Core;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/16/2018 2:47:28 PM
    public class ShowCustomersCommand : UserCommandBase
    {
        public override void Execute()
        {
            var c = (CustomerController) Kernel.DependencyResolver.GetObject(typeof(CustomerController));
            c.ShowView();
        }
    }
}
