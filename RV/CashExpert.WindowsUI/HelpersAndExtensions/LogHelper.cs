using CashExpert.Core;
using CashExpert.Core.Domain.Entities;
using CashExpert.WindowsUI.Configuration;
using System;

namespace CashExpert.WindowsUI.HelpersAndExtensions
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 4:29:25 PM
    public static class LogHelper
    {
        public static void WriteLog(LogTypes type, string message)
        {
            try
            {
                ActionLog log = new ActionLog
                {
                    CashMachineID = GeneralSettings.Get().CashMachineID,
                    ComputerName = Environment.MachineName,
                    LogDate = DateTime.Now,
                    LoggedUserName = Program.CurrentUser?.Fullname,
                    LogType = type,
                    Message = message
                };
                Kernel.DB?.LogRepository.SaveLogAsync(log);
            }
            catch { }
        }
    }
}
