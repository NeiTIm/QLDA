using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Data.EF
{
    internal class QLDuAnSolutionDbContextFactory : IDesignTimeDbContextFactory<QLDuAnDBContext>
    {
        public QLDuAnDBContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsetting.json")
               .Build();

            var connectionString = configuration.GetConnectionString("QLDuAnDatabase");
            var optionsBuilder = new DbContextOptionsBuilder<QLDuAnDBContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new QLDuAnDBContext(optionsBuilder.Options);
        }
    }
}
