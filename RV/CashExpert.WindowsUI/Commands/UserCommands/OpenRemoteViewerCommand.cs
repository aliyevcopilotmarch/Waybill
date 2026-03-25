using System.Diagnostics;
using System.IO;

namespace CashExpert.WindowsUI.Commands.UserCommands
{
    //Created by Tamerlan Rustambeyli, 5/31/2018 12:24:36 PM
    public class OpenRemoteViewerCommand : UserCommandBase
    {
        private const string RvName = "Cash Expert Remote Viewer.exe";
        public override void Execute()
        {
            try
            {
                if(!File.Exists(RvName))
                {
                    //Warning("Proqram faylı mövcud deyil");
                    Warning("პროგრამული ფაილი არ არსებობს ");
                    return;
                }
                Process.Start(RvName);
            }
            catch { }
        }
    }
}
