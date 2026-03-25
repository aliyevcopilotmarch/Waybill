using System;
using System.Threading.Tasks;

namespace CashExpert.Core.Services
{
    //Created by Tamerlan Rustambeyli, 5/5/2018 11:29:55 AM
    public static class Logger
    {
        public static Task WriteExceptionAsync(Exception ex) { return null; }
        public static Task WriteTextAsync(string text) { return null; }
    }
}
