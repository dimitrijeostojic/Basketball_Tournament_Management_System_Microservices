using Core;
using MediatR;

namespace Application.Group.GetById;

public sealed record GetGroupByIdRequest(Guid PublicId)
    : IRequest<Result<GetGroupByIdResponse>>;
