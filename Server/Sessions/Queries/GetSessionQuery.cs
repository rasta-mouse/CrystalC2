using Ardalis.Result;
using Mediator;
using Server.Sessions.Entities;

namespace Server.Sessions.Queries;

public record GetSessionQuery(
    uint Id)
    : IQuery<Result<SessionEntity>>;
