using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BStore
    {
        private DStore objtStore = new DStore();

        public List<EStore> ListCategories()
        {
            return objtStore.ListStore();
        }
        public int Create(EStore category, out string Message)
        {
            return objtStore.Create(category, out Message);
        }
        public bool Edit(EStore category, out string Message)
        {
            return objtStore.Edit(category, out Message);
        }
        public bool Delete(EStore category, out string Message)
        {
            return objtStore.Delete(category, out Message);
        }
    }
}
