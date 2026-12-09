using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BCustomers
    {
        private DCustomers objtCustomers = new DCustomers();

        public List<ECustomers> Listcustomerss()
        {
            return objtCustomers.ListCustomers();
        }
        public int Create(ECustomers customers, out string Message)
        {
            return objtCustomers.Create(customers, out Message);
        }
        public bool Update(ECustomers customers, out string Message)
        {
            return objtCustomers.Update(customers, out Message);
        }
        public bool Delete(ECustomers customers, out string Message)
        {
            return objtCustomers.Delete(customers, out Message);
        }
    }
}
