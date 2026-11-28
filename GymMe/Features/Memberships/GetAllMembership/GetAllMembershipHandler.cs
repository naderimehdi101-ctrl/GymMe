
namespace GymMe.Features.Membership.GetAllMembership;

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

public class GetAllMembershipHandler(AppDbContext db)
{
    public async Task<Result<CursorPagedResponse<MembershipResponse>>> HandleAsync(
        int? lastId,
        int pageSize,
        CancellationToken ct = default)
    {
        var pagedMemberships = await db.Memberships
        .AsNoTracking()
            .Where(x => lastId == null || x.Id > lastId)
            .OrderBy(x => x.Id)
            .Select(x => new MemberResponse(
                x.Id,
                x.MemberId,
                x.MemberName,
                x.GymPlanid,
                x.GymPlanName,
                x.GymPlanPrice,
                x.StartDate,
                x.EndDate,
                x.IsActive
            ));
            .ToCursorPageAsync(lastId, pageSize, x => x.Id, ct);

        return Result.Ok(pagedMemberships);
    }
}