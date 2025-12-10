using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RayAuditLog.EF.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public AppDbContext(): base("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = Logs")
        {
            
        } 

    }
}
