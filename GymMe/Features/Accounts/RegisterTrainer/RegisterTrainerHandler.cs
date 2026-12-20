
namespace GymMe.Features.Accounts.RegisterTrainer;

public sealed record RegisterTrainerRequest(
    string Email, 
    string Password);
    
public sealed record RegisterTrainerResponse(
    int ID, 
    string Email, 
    Role Role);

public sealed class RegisterTrainerHandler(
    AppDbContext db, 
    IPasswordHasher<User> hasher)
{
    public async Task<Result<RegisterTrainerResponse>> HandleAsync(
        RegisterTrainerRequest request, 
        CancellationToken ct)
    {
        var email = request.Email.ToLower().Trim();

        var emailExists = await db.Users.AnyAsync(x => x.Email == email);
        if (emailExists)
            return Result.Fail<RegisterTrainerResponse>("The Email already exists!");

        var user = new User
        {
            Email = email,
            Role = Role.Trainer
        };

        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new RegisterTrainerResponse(
            user.Id, 
            user.Email, 
            user.Role));
    }
}