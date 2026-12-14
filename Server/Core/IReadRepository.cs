using Ardalis.Specification;

namespace Server.Core;

public interface IReadRepository<T>
    : IReadRepositoryBase<T> where T
    : class, IAggregateRoot;
