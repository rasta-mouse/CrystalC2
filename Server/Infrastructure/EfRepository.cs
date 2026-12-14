using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Server.Core;

namespace Server.Infrastructure;

public class EfRepository<T>
    : RepositoryBase<T>, IReadRepository<T>, IRepository<T> where T
    : class, IAggregateRoot
{
    public EfRepository(
        AppDbContext dbContext)
        : base(dbContext) { }

    public EfRepository(
        AppDbContext dbContext,
        ISpecificationEvaluator specificationEvaluator)
        : base(dbContext, specificationEvaluator) { }
}
