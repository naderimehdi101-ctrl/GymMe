namespace GymMe.Infrastructures;

public static class AuthenticationExtension
{
    public static WebApplicationBuilder AddAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();

        builder.Services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, JwtSigningKeyProvider>(
                (bearerOptions, jwtOptions, keyProvider) =>
        {
            var jwt = jwtOptions.Value;

            bearerOptions.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero,

                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,

                IssuerSigningKey = keyProvider.SigningKey
            };
        });
        return builder;
    }
}

public static class AuthorizationExtension
{
    public static WebApplicationBuilder AddAuthorization(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("Member", policy => policy.RequireRole("Member"));
            options.AddPolicy("Trainer", policy => policy.RequireRole("Trainer"));
            options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
        });
        return builder;
    }
}