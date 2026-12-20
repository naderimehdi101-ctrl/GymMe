namespace GymMe.Features.Members.DeleteMember;

public sealed class DeleteMemberHandler(AppDbContext db)
{
    public async Task<Result> HandleAsync(
        int id,
        CancellationToken ct = default)
    {
        var foundMember = await db.Members.FindAsync([id], ct);
        if (foundMember is null)
            return Result.Fail(new NotFoundError("Member", id));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var hasActiveMembership = await db.Memberships
            .AnyAsync(x => x.MemberId == foundMember.Id && x.EndDate >= today, ct);

        if (hasActiveMembership)
            return Result.Fail(new ConflictError("Member has an active membership!"));

        var expiredMemberships = await db.Memberships
            .Where(x => x.MemberId == foundMember.Id && x.EndDate < today)
            .ToListAsync(ct);
        db.Memberships.RemoveRange(expiredMemberships); 

        db.Members.Remove(foundMember);
        await db.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
