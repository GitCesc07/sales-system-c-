using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class EDollarExchangeRate
    {
        public int Id { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EUsers oUserCreator { get; set; }
        public EUsers oUserModification { get; set; }
    }
}
