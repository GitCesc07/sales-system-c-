using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BBrands
    {
        private DBrands objtBrand = new DBrands();

        public List<EBrands> ListBrands()
        {
            return objtBrand.ListBrands();
        }
        public int Create(EBrands brand, out string Message)
        {
            return objtBrand.Create(brand, out Message);
        }
        public bool Edit(EBrands brand, out string Message)
        {
            return objtBrand.Edit(brand, out Message);
        }
        public bool Delete(EBrands brand, out string Message)
        {
            return objtBrand.Delete(brand, out Message);
        }
    }
}
