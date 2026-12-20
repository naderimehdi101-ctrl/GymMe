
namespace GymMe.Features.Memberships.GetAllMembership;

public sealed record MembershipResponse(
    int Id,
    int MemberId,
    string MemberName,
    int GymPlanId,
    string GymPlanName,
    decimal GymPlanPrice,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsActive
);

public sealed class GetAllMembershipHandler(AppDbContext db)
{
    public async Task<Result<CursorPagedResponse<MembershipResponse>>> HandleAsync(
        [AsParameters] PaginationQuery query,
        CancellationToken ct = default)
    {
        var pagedMemberships = await db.Memberships
        .AsNoTracking()
            .Where(x => query.LastId == null || x.Id > query.LastId)
            .OrderBy(x => x.Id)
            .Select(x => new MembershipResponse(
                x.Id,
                x.MemberId,
                x.Member.Name,
                x.GymPlanId,
                x.GymPlan.Name,
                x.GymPlan.Price,
                x.StartDate,
                x.EndDate,
                x.IsActive
            ))
            .ToCursorPageAsync(query.LastId, query.PageSize, x => x.Id, ct);

        return Result.Ok(pagedMemberships);
    }
}