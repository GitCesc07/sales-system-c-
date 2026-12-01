using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class ECustomers
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Cellular { get; set; }
        public string Ruc { get; set; }
        public string Contact { get; set; }
        public bool State { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EUsers oUserCreator { get; set; }
        public EUsers oUserModification { get; set; }        
    }
}
