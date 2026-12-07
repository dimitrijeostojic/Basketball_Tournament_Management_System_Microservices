using Application.Common;
using Core;
using Domain.Abstractions;
using Domain.RepositoryInterfaces;
using MediatR;

namespace Application.Group.Delete;

internal sealed class DeleteGroupRequestHandler(IGroupRepository groupRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteGroupRequest, Result<DeleteGroupResponse>>
{
    private readonly IGroupRepository _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
    private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

    public async Task<Result<DeleteGroupResponse>> Handle(DeleteGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByPublicIdAsync(request.PublicId, cancellationToken);
        if (group is null)
            return Result<DeleteGroupResponse>.Failure(ApplicationErrors.NotFound);

        // Grupa koja jos ima timove ne moze biti obrisana. Provera je izricita,
        // jer bi EF Core pracenim timovima u suprotnom samo ponistio GroupId
        // i timovi bi ostali bez grupe.
        if (group.Teams.Count > 0)
            return Result<DeleteGroupResponse>.Failure(ApplicationErrors.GroupHasTeams);

        _groupRepository.Delete(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteGroupResponse>.Success(new DeleteGroupResponse
        {
            PublicId = group.PublicId,
            GroupName = group.GroupName
        });
    }
}
