using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BSuppliers
    {
        private DSuppliers objtSuppliers = new DSuppliers();

        public List<ESuppliers> ListSuppliers()
        {
            return objtSuppliers.ListSuppliers();
        }
        public int Create(ESuppliers supplier, out string Message)
        {
            return objtSuppliers.Create(supplier, out Message);
        }
        public bool Update(ESuppliers supplier, out string Message)
        {
            return objtSuppliers.Update(supplier, out Message);
        }
        public bool Delete(ESuppliers supplier, out string Message)
        {
            return objtSuppliers.Delete(supplier, out Message);
        }
    }
}
