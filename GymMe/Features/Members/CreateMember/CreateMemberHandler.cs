namespace GymMe.Features.Members.CreateMember;

public sealed record CreateMemberRequest(
    string Name, 
    DateOnly DateOfBirth, 
    int GymPlanId);
    
public sealed record MemberResponse(
    int Id, 
    string Name, 
    int Age, 
    int GymPlanId, 
    string GymPlanName, 
    decimal GymPlanPrice);

public sealed class CreateMemberHandler(AppDbContext db)
{
    public async Task<Result<MemberResponse>> HandleAsync(
        CreateMemberRequest request,
        CancellationToken ct = default)
    {
        var plan = await db.Plans.FindAsync(request.GymPlanId);
        if (plan is null)
            return Result.Fail<MemberResponse>($"No Plan found with that ID: {request.GymPlanId}!");

        var newMember = new Member
        {
            Name = request.Name,
            DateOfBirth = request.DateOfBirth,
            GymPlanId = request.GymPlanId,
            GymPlan = plan
        };

        db.Members.Add(newMember);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new MemberResponse(
            newMember.Id,
            newMember.Name,
            newMember.Age,
            newMember.GymPlanId,
            plan.Name,
            plan.Price
        ));
    }
}