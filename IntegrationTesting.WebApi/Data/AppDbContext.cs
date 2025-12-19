using IntegrationTesting.WebApi.Models;
using System.Data.Entity;

namespace IntegrationTesting.WebApi.Data
{
    public class AppDbContext: DbContext
    { 
        public DbSet<Customer> Customers { get; set; }


        public AppDbContext() : base("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = Logs")
        {

        }

    }
}
