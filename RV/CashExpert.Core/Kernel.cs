using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using CashExpert.Core.Infrastructure;

namespace CashExpert.Core
{
    //Created by Tamerlan Rustambeyli, 5/12/2018 3:25:07 PM
    public static class Kernel
    {
        private static IUnitOfWork db = null;
        public static IUnitOfWork DB
        {
            set
            {
                //if (db != null) throw new InvalidOperationException("Database object cannot be changed once it is set");
                db = value;
            }
            get
            {
                return db;
            }
        }
        public static NinjectDependencyResolver DependencyResolver { get; set; }
        public static readonly User CurrentUser;
    }
}