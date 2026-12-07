using Core;
using MediatR;

namespace Application.Group.Update;

public sealed class UpdateGroupRequest
    : IRequest<Result<UpdateGroupResponse>>
{
    public Guid PublicId { get; set; }
    public required string Name { get; set; }
}
