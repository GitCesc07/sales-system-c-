using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BUsers
    {
        private DUsers objtUser = new DUsers();

        public List<EPermissions> ListUsers()
        {
            return objtUser.ListUsers();
        }
        public List<EUsers> ListUsersGrid()
        {
            return objtUser.ListUsersGrid();
        }

        public int CreateFirstUser(EUsers users, out string Message)
        {
            return objtUser.CreateFirstUser(users, out Message);
        }
        public int Create(EUsers users, out string Message)
        {
            return objtUser.Create(users, out Message);
        }
        public bool Edit(EUsers users, out string Message)
        {
            return objtUser.Edit(users, out Message);
        }
        public bool Delete(EUsers users, out string Message)
        {
            return objtUser.Delete(users, out Message);
        }
    }
}
