using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PetShopItems.Data
{
   public class Ad
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Created { get; set; }
        public string Autor { get; set; }

        public double Price { get; set; }
        public string Currency { get; set; }

    }
}
