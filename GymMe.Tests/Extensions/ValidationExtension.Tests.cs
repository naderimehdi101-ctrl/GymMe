
namespace GymMe.Tests.Extensions;

public class ValidationExtensionsTests
{
    private readonly InlineValidator<string> _emailValidator = new();
    private readonly InlineValidator<string> _passwordValidator = new();
    private readonly InlineValidator<string> _personNameValidator = new();
    private readonly InlineValidator<int> _memberAgeValidator = new();
    private readonly InlineValidator<string> _planNameValidator = new();
    private readonly InlineValidator<decimal> _planPriceValidator = new();
    private readonly InlineValidator<int> _idValidator = new();
    private readonly InlineValidator<int> _memberIdValidator = new();
    private readonly InlineValidator<int> _planIdValidator = new();
    private readonly InlineValidator<int> _sessionDurationValidator = new();
    private readonly InlineValidator<string> _focusAreaValidator = new();
    private readonly InlineValidator<DateTime> _scheduleDateValidator = new();

    public ValidationExtensionsTests()
    {
        _emailValidator.RuleFor(x => x).ValidEmail();
        _passwordValidator.RuleFor(x => x).ValidPassword();
        _personNameValidator.RuleFor(x => x).ValidPersonName();
        _memberAgeValidator.RuleFor(x => x).ValidMemberAge();
        _planNameValidator.RuleFor(x => x).ValidPlanName();
        _planPriceValidator.RuleFor(x => x).ValidPlanPrice();
        _memberIdValidator.RuleFor(x => x).ValidMemberId();
        _planIdValidator.RuleFor(x => x).ValidPlanId();
        _sessionDurationValidator.RuleFor(x => x).ValidSessionDuration();
        _focusAreaValidator.RuleFor(x => x).ValidFocusArea();
        _scheduleDateValidator.RuleFor(x => x).ValidScheduleDate();
    }

    // --- ValidEmail ---
    [Fact]
    public void ValidEmail_Valid_Passes() =>
        Assert.True(_emailValidator.Validate("user@gymme.com").IsValid);

    [Fact]
    public void ValidEmail_TooLong_Fails() =>
        Assert.Single(_emailValidator.Validate(new string('a', 91) + "@gymme.com").Errors,
            e => e.ErrorMessage == "Email must not exceed 100 characters.");

    [Theory]
    [InlineData("", "Email is required.")]
    [InlineData("not-an-email", "Invalid email format.")]
    public void ValidEmail_Invalid_Fails(string email, string expectedError) =>
        Assert.Single(_emailValidator.Validate(email).Errors, e => e.ErrorMessage == expectedError);

    // --- ValidPassword ---
    [Fact]
    public void ValidPassword_Valid_Passes() =>
        Assert.True(_passwordValidator.Validate("12345678").IsValid);

    [Fact]
    public void ValidPassword_TooLong_Fails() =>
        Assert.Single(_passwordValidator.Validate(new string('x', 101)).Errors,
            e => e.ErrorMessage == "Password must not exceed 100 characters.");

    [Theory]
    [InlineData("", "Password is required.")]
    [InlineData("1234567", "Password must be at least 8 characters.")]
    public void ValidPassword_Invalid_Fails(string password, string expectedError) =>
        Assert.Single(_passwordValidator.Validate(password).Errors, e => e.ErrorMessage == expectedError);


    // --- ValidPersonName ---
    [Fact]
    public void ValidPersonName_Valid_Passes() =>
        Assert.True(_personNameValidator.Validate("Mehdi").IsValid);

    [Fact]
    public void ValidPersonName_TooLong_Fails() =>
        Assert.Single(_personNameValidator.Validate(new string('a', 51)).Errors,
            e => e.ErrorMessage == "Name must not exceed 50 characters.");

    [Theory]
    [InlineData("", "Name is required.")]
    [InlineData("Me", "Name must be at least 3 characters.")]
    public void ValidPersonName_Invalid_Fails(string name, string expectedError) =>
        Assert.Single(_personNameValidator.Validate(name).Errors, e => e.ErrorMessage == expectedError);

    // --- ValidMemberAge ---
    [Theory]
    [InlineData(14)]
    [InlineData(30)]
    [InlineData(85)]
    public void ValidMemberAge_Valid_Passes(int age) =>
        Assert.True(_memberAgeValidator.Validate(age).IsValid);

    [Theory]
    [InlineData(13)]
    [InlineData(86)]
    public void ValidMemberAge_OutOfRange_Fails(int age)
    {
        var result = _memberAgeValidator.Validate(age);
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Member age must be between 14 and 85.");
    }

    // --- ValidPlanName ---
    [Fact]
    public void ValidPlanName_Valid_Passes() =>
        Assert.True(_planNameValidator.Validate("Gold Plan").IsValid);

    [Fact]
    public void ValidPlanName_TooLong_Fails() =>
        Assert.Single(_planNameValidator.Validate(new string('a', 51)).Errors,
            e => e.ErrorMessage == "Plan name must not exceed 50 characters.");

    [Theory]
    [InlineData("", "Plan name is required.")]
    [InlineData("Go", "Plan name must be at least 3 characters.")]
    public void ValidPlanName_Invalid_Fails(string planName, string expectedError) =>
        Assert.Single(_planNameValidator.Validate(planName).Errors, e => e.ErrorMessage == expectedError);


    // --- ValidPlanPrice ---
    public static IEnumerable<object[]> ValidPlanPrices() =>
    [
        [1m],
        [49.99m],
        [1000m]
    ];

    public static IEnumerable<object[]> InvalidPlanPrices() =>
    [
        [0m],
        [-10m],
        [1000.01m]
    ];

    [Theory]
    [MemberData(nameof(ValidPlanPrices))]
    public void ValidPlanPrice_Valid_Passes(decimal price) =>
        Assert.True(_planPriceValidator.Validate(price).IsValid);

    [Theory]
    [MemberData(nameof(InvalidPlanPrices))]
    public void ValidPlanPrice_OutOfRange_Fails(decimal price)
    {
        var result = _planPriceValidator.Validate(price);
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Price must be between 1 and 1000€.");
    }

    // --- ValidMemberId ---
    [Theory]
    [InlineData(1)]
    [InlineData(42)]
    public void ValidMemberId_Valid_Passes(int memberId) =>
        Assert.True(_memberIdValidator.Validate(memberId).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ValidMemberId_NotGreaterThanZero_Fails(int memberId)
    {
        var result = _memberIdValidator.Validate(memberId);
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Member id must be greater than 0.");
    }

    // --- ValidPlanId ---
    [Theory]
    [InlineData(1)]
    [InlineData(42)]
    public void ValidPlanId_Valid_Passes(int planId) =>
        Assert.True(_planIdValidator.Validate(planId).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ValidPlanId_NotGreaterThanZero_Fails(int planId)
    {
        var result = _planIdValidator.Validate(planId);
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Plan id must be greater than 0.");
    }

    // --- ValidSessionDuration ---
    [Theory]
    [InlineData(30)]
    [InlineData(45)]
    [InlineData(60)]
    [InlineData(90)]
    public void ValidSessionDuration_AllowedValues_Passes(int duration) =>
        Assert.True(_sessionDurationValidator.Validate(duration).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    [InlineData(50)]
    [InlineData(120)]
    public void ValidSessionDuration_InvalidValues_Fails(int duration)
    {
        var result = _sessionDurationValidator.Validate(duration);
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Session duration must be 30, 45, 60, or 90 minutes.");
    }

    // --- ValidFocusArea ---
    [Fact]
    public void ValidFocusArea_Valid_Passes() =>
        Assert.True(_focusAreaValidator.Validate("Cardio").IsValid);

    [Fact]
    public void ValidFocusArea_TooLong_Fails() =>
        Assert.Single(_focusAreaValidator.Validate(new string('a', 101)).Errors,
            e => e.ErrorMessage == "Focus area must not exceed 100 characters.");

    [Theory]
    [InlineData("", "Focus area is required.")]
    [InlineData("Ca", "Focus area must be at least 3 characters.")]
    public void ValidFocusArea_Invalid_Fails(string focusArea, string expectedError) =>
        Assert.Single(_focusAreaValidator.Validate(focusArea).Errors, e => e.ErrorMessage == expectedError);

    // --- ValidScheduleDate ---
    [Fact]
    public void ValidScheduleDate_FutureDate_Passes() =>
        Assert.True(_scheduleDateValidator.Validate(DateTime.UtcNow.AddHours(1)).IsValid);

    [Theory]
    [InlineData(-5)]
    [InlineData(-60)]
    public void ValidScheduleDate_PastDate_Fails(int minutesOffset)
    {
        var result = _scheduleDateValidator.Validate(DateTime.UtcNow.AddMinutes(minutesOffset));
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Schedule date must be in the future.");
    }

    [Fact]
    public void ValidScheduleDate_DefaultDate_Fails()
    {
        var result = _scheduleDateValidator.Validate(default(DateTime));
        Assert.False(result.IsValid);
        Assert.Single(result.Errors);
        Assert.Contains(result.Errors, e => e.ErrorMessage == "Schedule date must be in the future.");
    }
}
