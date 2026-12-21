


var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<JwtSigningKeyProvider>();    

builder.AddHealthChecks();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=GymMe.db"));

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddHostedService<IdempotencyCleanupService>();
builder.Services.AddHostedService<MembershipExpirationService>();
builder.Services.AddHostedService<TrainingSessionCompletionService>();

builder.Services.AddOutputCache();
builder.Services.AddRateLimiting(builder.Configuration);

builder.AddApplicationServices();

builder.AddAuthentication();
builder.AddAuthorization();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.AddSwaggerAuth();

var app = builder.Build();

// Database Creation
await app.SeedDatabaseAsync();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseOutputCache();

app.UseSwaggerAndSwaggerUI();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapEndpoints(typeof(Program).Assembly);

app.MapHealthEndpoints();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();