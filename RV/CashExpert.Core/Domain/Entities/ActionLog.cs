using System;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/19/2018 4:19:20 PM

    public enum LogTypes { Info = 1, Warning = 2, Error = 3, Action = 4 }
    public class ActionLog
    {
        public int ID { get; set; }
        public LogTypes LogType { get; set; }
        public DateTime LogDate { get; set; }
        public string ComputerName { get; set; }
        public int CashMachineID { get; set; }
        public string LoggedUserName { get; set; }
        public string Message { get; set; }
    }
}
