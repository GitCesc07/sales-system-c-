using DataLayer;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class BPermissions
    {
        private DPermissions objtPermission = new DPermissions();

        public List<EPermissions> ListPermissions(int Id)
        {
            return objtPermission.GetPermissionsByUser(Id);
        }
        public int CreateFirstPermission(EPermissions permissions, out string Message)
        {
            return objtPermission.CreateFirstPermission(permissions, out Message);
        }
        public int Create(EPermissions permissions, out string Message)
        {
            return objtPermission.Create(permissions, out Message);
        }
        public bool Edit(EPermissions permissions, out string Message)
        {
            return objtPermission.Edit(permissions, out Message);
        }
    }
}
