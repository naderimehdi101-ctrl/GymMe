namespace GymMe.Features.Members.GetAllMembers;

public sealed record MemberResponse(
    int Id, 
    string Name, 
    int Age, 
    int GymPlanId, 
    string GymPlanName, 
    decimal GymPlanPrice);

public sealed class GetAllMembersHandler(AppDbContext db)
{
    public async Task<Result<CursorPagedResponse<MemberResponse>>> HandleAsync(
        [AsParameters] PaginationQuery query,
        CancellationToken ct = default)
    {
        var pagedMembers = await db.Members
        .AsNoTracking()
            .Where(x => query.LastId == null || x.Id > query.LastId)
            .OrderBy(x => x.Id)
            .Select(x => new MemberResponse(
                x.Id,
                x.Name,
                x.Age,
                x.GymPlanId,
                x.GymPlan.Name,
                x.GymPlan.Price
            ))
            .ToCursorPageAsync(query.LastId, query.PageSize, x => x.Id, ct);
            
            return Result.Ok(pagedMembers);
    }
}