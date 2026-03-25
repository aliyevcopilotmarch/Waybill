using CashExpert.Core.Domain.Abstract;
using CashExpert.Core.Domain.Entities;
using System;

namespace CashExpert.Core.Factory
{
    //Created by Tamerlan Rustambeyli, 5/8/2018 11:10:40 AM
    public class StandartInvoiceFactory : IInvoiceFactory
    {
        public Invoice CreateFromType(InvoiceTypes type, IUnitOfWork db)
        {
            switch (type)
            {
                case InvoiceTypes.Selling: return new Selling() { Configuration = InvoiceConfiguration.CreateFromSettings(db.Settings) };
                case InvoiceTypes.Return: return new Return() { Configuration = InvoiceConfiguration.CreateFromSettings(db.Settings) };
                default: throw new InvalidOperationException("Cannot recognize invoice type " + (int)type);
            }
        }
    }
}
