using Mediator;
using Server.Sessions.Entities;

namespace Server.Sessions.Queries;

public record ListSessionsQuery
    : IQuery<List<SessionEntity>>;
