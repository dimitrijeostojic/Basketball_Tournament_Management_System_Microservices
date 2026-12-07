using Core;
using MediatR;

namespace Application.Group.Delete;

public sealed class DeleteGroupRequest
    : IRequest<Result<DeleteGroupResponse>>
{
    public required Guid PublicId { get; set; }
}
