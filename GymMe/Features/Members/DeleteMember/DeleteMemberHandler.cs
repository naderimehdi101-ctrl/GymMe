namespace GymMe.Features.Members.DeleteMember;

public class DeleteMemberHandler(AppDbContext db)
{
    public async Task<Result> HandleAsync(
        int id,
        CancellationToken ct)
    {
        var foundMember = await db.Members.FindAsync(id);
        if (foundMember is null)
            return Result.Fail(new NotFoundError("Member", id));

        var hasMembership = await db.Memberships.AnyAsync(x => x.MemberId == foundMember.Id && x.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow));
        if (hasMembership)
            return Result.Fail(new ConflictError("Member has an active membership!"));

        db.Members.Remove(foundMember);
        await db.SaveChangesAsync(ct);
        
        return Result.Ok();
    }
}