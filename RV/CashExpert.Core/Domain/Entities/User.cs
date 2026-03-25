using System.Collections.Generic;
using System.Linq;

namespace CashExpert.Core.Domain.Entities
{
    //Created by Tamerlan Rustambeyli, 5/4/2018 5:44:25 PM
    public enum AuthenticationModes { UsernamePassword = 1, Barcode = 2 }

    public class User
    {
        public int ID { get; set; }
        public string Fullname { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Barcode { get; set; }
        public string MagneticID { get; set; }
        public bool IsAdministrator { get; set; }
        public IEnumerable<UserPermission> Permissions { get; set; }

        public UserPermission GetPermission(InvoiceTypes type)
        {
            UserPermission p = Permissions.FirstOrDefault(x => x.Invoice == type);
            if (p == null) p = new UserPermission();
            return p;
        }
    }
}
