using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BCategories
    {
        private DCategories objtCategory = new DCategories();

        public List<ECategories> ListCategories()
        {
            return objtCategory.ListCategories();
        }
        public int Create(ECategories category, out string Message)
        {
            return objtCategory.Create(category, out Message);
        }
        public bool Edit(ECategories category, out string Message)
        {
            return objtCategory.Edit(category, out Message);
        }
        public bool Delete(ECategories category, out string Message)
        {
            return objtCategory.Delete(category, out Message);
        }
    }
}
