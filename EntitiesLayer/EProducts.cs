using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class EProducts
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public string Name { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal AveragePrice { get; set; }
        public int MinimumQuantity { get; set; }
        public int MaximumQuantity { get; set; }
        public bool State { get; set; }
        public bool Expiration { get; set; }
        public DateTime DueDate { get; set; }
        public string Image { get; set; }
        public decimal Price1 { get; set; }
        public decimal Utility1 { get; set; }
        public decimal Price2 { get; set; }
        public decimal Utility2 { get; set; }
        public decimal Price3 { get; set; }
        public decimal Utility3 { get; set; }
        public decimal Price4 { get; set; }
        public decimal Utility4 { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EBrands oBrands { get; set; }
        public ECategories oCategories { get; set; }
        public EUnitOfMeasurement oUnitOfMeasurement { get; set; }
        public EStore oStore { get; set; }
        public EUsers oUsersCreator { get; set; }
        public EUsers oUsersModification { get; set; }
    }
}