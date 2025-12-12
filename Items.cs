using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopItems.Data
{
    public class Items
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; }
        public string AnimalType { get; set; }
        public double Price { get; set; }
        public double Quantity { get; set; }

        public string Company { get; set; }

       


        public Items(string ProductName, string AnimalType, double Price, double Quantity, string Company)
        {
            Id = Guid.NewGuid();
            this.ProductName = ProductName;
            this.AnimalType = AnimalType;
            this.Price = Price;
            this.Quantity = Quantity;
            this.Company = Company;
            

        }
      
    }
}
