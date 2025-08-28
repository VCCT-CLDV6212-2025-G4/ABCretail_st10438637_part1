using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ABCretail.Models;

namespace ABCretail.Data
{
    public class ABCretailContext : DbContext
    {
        public ABCretailContext (DbContextOptions<ABCretailContext> options)
            : base(options)
        {
        }

        public DbSet<ABCretail.Models.CustomerM> CustomerM { get; set; } = default!;
        public DbSet<ABCretail.Models.ProductM> ProductM { get; set; } = default!;
        public DbSet<ABCretail.Models.OrderM> OrderM { get; set; } = default!;
    }
}
