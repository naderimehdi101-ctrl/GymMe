namespace GymMe.Features.GymPlans.DeletePlan;

public sealed class DeletePlanHandler(AppDbContext db)
{
    public async Task<Result> HandleAsync(
        int id,
        CancellationToken ct = default)
        {
            var foundPlan = await db.Plans.FindAsync([id], ct);
            if(foundPlan is null)
                return Result.Fail(new NotFoundError("Plan", id));
                
            var hasMember = await db.Members.AnyAsync(x => x.GymPlanId == foundPlan.Id, ct);
            if(hasMember)
                return Result.Fail(new ConflictError("Plan has active members"));
                
            var hasMembership = await db.Memberships.AnyAsync(x => x.GymPlanId == foundPlan.Id, ct);
            if(hasMembership)
                return Result.Fail(new ConflictError("Plan has active memberships"));
                
            db.Plans.Remove(foundPlan);
            await db.SaveChangesAsync(ct);
            
            return Result.Ok();        
        }
}