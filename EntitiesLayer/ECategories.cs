using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class ECategories
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool State { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EUsers oUsersCreator { get; set; }
        public EUsers oUsersModification { get; set; }
    }
}