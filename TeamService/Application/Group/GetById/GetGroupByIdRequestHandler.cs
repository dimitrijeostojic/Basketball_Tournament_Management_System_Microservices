using Application.Common;
using Core;
using Domain.RepositoryInterfaces;
using MediatR;

namespace Application.Group.GetById;

internal sealed class GetGroupByIdRequestHandler(IGroupRepository groupRepository)
    : IRequestHandler<GetGroupByIdRequest, Result<GetGroupByIdResponse>>
{
    private readonly IGroupRepository _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));

    public async Task<Result<GetGroupByIdResponse>> Handle(GetGroupByIdRequest request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByPublicIdAsync(request.PublicId, cancellationToken);
        if (group is null)
            return Result<GetGroupByIdResponse>.Failure(ApplicationErrors.NotFound);

        return Result<GetGroupByIdResponse>.Success(new GetGroupByIdResponse
        {
            GroupName = group.GroupName
        });
    }
}
