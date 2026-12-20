namespace GymMe.Features.Members.GetMember;

public sealed record MemberResponse
(
    int Id, 
    string Name, 
    int Age, 
    int GymPlanId, 
    string GymPlanName, 
    decimal GymPlanPrice, 
    Guid Version);

public sealed class GetMemberHandler(AppDbContext db)
{
    public async Task<Result<MemberResponse>> HandleAsync(int id, CancellationToken ct = default)
    {
        var member = await db.Members
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(x => new MemberResponse(
            x.Id,
            x.Name,
            x.Age,
            x.GymPlanId,
            x.GymPlan.Name,
            x.GymPlan.Price,
            x.Version
    ))
    .FirstOrDefaultAsync(ct);

        if (member is null)
            return Result.Fail<MemberResponse>($"No Member found with that ID: {id}!");

        return Result.Ok(member);
    }
}