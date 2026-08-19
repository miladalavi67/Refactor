using Volo.Abp.Domain.Entities;

namespace IKCO.AfterSales.Domain
{
    public abstract class AggregateRoot<TId> : Entity<TId>
        where TId : notnull
    {
    }
}
