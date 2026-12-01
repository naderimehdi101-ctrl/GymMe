using FluentValidation;

namespace GymMe.Extensions;

public static class ValidationExtensions
{
    private static readonly int[] AllowedDurations = [30, 45, 60, 90];

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

    public static IRuleBuilderOptions<T, string> ValidPassword<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");

    public static IRuleBuilderOptions<T, string> ValidPersonName<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(3).WithMessage("Name must be at least 3 characters.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

    public static IRuleBuilderOptions<T, int> ValidMemberAge<T>(this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .InclusiveBetween(14, 85).WithMessage("Member age must be between 14 and 85.");

    public static IRuleBuilderOptions<T, string> ValidPlanName<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Plan name is required.")
            .MinimumLength(3).WithMessage("Plan name must be at least 3 characters.")
            .MaximumLength(50).WithMessage("Plan name must not exceed 50 characters.");

    public static IRuleBuilderOptions<T, decimal> ValidPlanPrice<T>(this IRuleBuilder<T, decimal> ruleBuilder)
        => ruleBuilder
            .InclusiveBetween(1m, 1000m).WithMessage("Price must be between 1 and 1000€.");

    public static IRuleBuilderOptions<T, int> ValidId<T>(this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Id must be greater than 0.");

    public static IRuleBuilderOptions<T, int> ValidMemberId<T>(this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Member id must be greater than 0.");

    public static IRuleBuilderOptions<T, int> ValidPlanId<T>(this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .GreaterThan(0).WithMessage("Plan id must be greater than 0.");

    public static IRuleBuilderOptions<T, int> ValidSessionDuration<T>(this IRuleBuilder<T, int> ruleBuilder)
        => ruleBuilder
            .Must(duration => AllowedDurations.Contains(duration))
            .WithMessage("Session duration must be 30, 45, 60, or 90 minutes.");

    public static IRuleBuilderOptions<T, string> ValidFocusArea<T>(this IRuleBuilder<T, string> ruleBuilder)
        => ruleBuilder
            .NotEmpty().WithMessage("Focus area is required.")
            .MinimumLength(3).WithMessage("Focus area must be at least 3 characters.")
            .MaximumLength(100).WithMessage("Focus area must not exceed 100 characters.");

    public static IRuleBuilderOptions<T, DateTime> ValidScheduleDate<T>(this IRuleBuilder<T, DateTime> ruleBuilder)
        => ruleBuilder
            .GreaterThan(_ => DateTime.UtcNow)
            .WithMessage("Schedule date must be in the future.");
}
