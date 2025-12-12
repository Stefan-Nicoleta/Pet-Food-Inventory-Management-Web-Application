using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PetShopItems.Data
{
    public class PetShopDbContext : DbContext
    {
        public PetShopDbContext(DbContextOptions options) : base(options)
        {
        }

        protected PetShopDbContext()
        {
        }

        public DbSet<Items> Items { get; set; }

       

    }
}
