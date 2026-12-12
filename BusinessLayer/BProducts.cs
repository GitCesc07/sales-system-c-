using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BProducts
    {
        private DProducts objtProduct = new DProducts();

        public List<EProducts> ListProducts()
        {
            return objtProduct.ListProducts();
        }
        public int Create(EProducts product, out string Message)
        {
            return objtProduct.Create(product, out Message);
        }
        public bool Edit(EProducts product, out string Message)
        {
            return objtProduct.Edit(product, out Message);
        }
        public bool Delete(EProducts product, out string Message)
        {
            return objtProduct.Delete(product, out Message);
        }
    }
}
