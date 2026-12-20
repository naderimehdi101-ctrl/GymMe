namespace GymMe.Features.Memberships.CreateMembership;

public sealed record CreateMembershipRequest(int MemberId, int GymPlanId, int DurationMonths);

public sealed record MembershipResponse(
    int ID,
    int MemberId,
    string MemberName,
    int GymPlanId,
    string GymPlanName,
    decimal PricePaid,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsActive
);

public sealed class CreateMembershipHandler(AppDbContext db)
{
    public async Task<Result<MembershipResponse>> HandleAsync(
        CreateMembershipRequest request,
        CancellationToken ct)
    {
        var startDate = DateOnly.FromDateTime(DateTime.UtcNow);

        var member = await db.Members.FindAsync([request.MemberId], ct);
        if (member is null)
            return Result.Fail<MembershipResponse>(new NotFoundError("Member", request.MemberId));

        var plan = await db.Plans.FindAsync([request.GymPlanId], ct);
        if (plan is null)
            return Result.Fail<MembershipResponse>(new NotFoundError("Plan", request.GymPlanId));

        var hasActiveMembership = await db.Memberships.AnyAsync(m => m.MemberId == member.Id && m.EndDate >= startDate, ct);
        if (hasActiveMembership)
            return Result.Fail<MembershipResponse>(new ConflictError("Member has already an active Membership!"));

        member.Version = Guid.NewGuid();

        var membership = new Membership
        {
            MemberId = request.MemberId,
            Member = member,
            GymPlanId = request.GymPlanId,
            GymPlan = plan,
            StartDate = startDate,
            EndDate = startDate.AddMonths(request.DurationMonths),
            DurationMonths = request.DurationMonths
        };

        db.Memberships.Add(membership);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new MembershipResponse(
            membership.Id,
            membership.MemberId,
            member.Name,
            membership.GymPlanId,
            plan.Name,
            plan.Price,
            membership.StartDate,
            membership.EndDate,
            membership.IsActive
        ));
    }
}