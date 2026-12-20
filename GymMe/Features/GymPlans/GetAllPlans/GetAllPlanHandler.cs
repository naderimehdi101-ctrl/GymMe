namespace GymMe.Features.GymPlans.GetAllPlans;

public sealed record GymPlanResponse(
    int Id, 
    string Name, 
    decimal Price);

public sealed class GetAllPlansHandler(AppDbContext db)
{
    public async Task<Result<CursorPagedResponse<GymPlanResponse>>> HandleAsync(
        [AsParameters] PaginationQuery query,
        CancellationToken ct = default)
    {
        var pagedPlans = await db.Plans
            .AsNoTracking()
            .Where(x => query.LastId == null || x.Id > query.LastId)
            .OrderBy(x => x.Id)
            .Select(x => new GymPlanResponse(x.Id, x.Name, x.Price))
            .ToCursorPageAsync(query.LastId, query.PageSize, x => x.Id, ct);
            
        return Result.Ok(pagedPlans);
    }
}