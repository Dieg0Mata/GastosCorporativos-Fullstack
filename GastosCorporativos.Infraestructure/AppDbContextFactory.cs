using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace GastosCorporativos.Infraestructure
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<IGastoRepository>
    {
        public IGastoRepository CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<IGastoRepository>();

            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=GastosDb;Trusted_Connection=True;MultipleActiveResultSets=true");

            return new IGastoRepository(optionsBuilder.Options);
        }
    }
}
