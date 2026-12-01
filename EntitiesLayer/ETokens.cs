using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class Tokens
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public bool Confirmation { get; set; }
        public EUsers oUser { get; set; }
        public DateTime ExpirationAt { get; set; }
    }
}