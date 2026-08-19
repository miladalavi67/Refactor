using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IKCO.AfterSales.Domain.Parts;
using IKCO.AfterSales.EntityFrameworkCore;
using Volo.Abp.DependencyInjection;

namespace IKCO.AfterSales.EntityFrameworkCore
{
    public interface IDbContextProvider<TDbContext>
        where TDbContext : DbContext
    {
        TDbContext DbContext { get; }
    }

    public class DbContextProvider<TDbContext> : IDbContextProvider<TDbContext>
        where TDbContext : DbContext
    {
        public TDbContext DbContext { get; }

        public DbContextProvider(TDbContext dbContext)
        {
            DbContext = dbContext;
        }
    }
}
