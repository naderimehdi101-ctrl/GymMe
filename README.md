# GymMe 🏋️‍♂️

A modern backend API for Gym Management built with **.NET Core Minimal APIs**, **Entity Framework Core**, **FluentValidation**, and a clean **Vertical Slices (Feature-First) Architecture**.

---

## 📂 Project Directory Structure

# Main Project (GymMe)

```text

GymMe (Solution)
├── GymMe (Project)
│   ├── BackgroundServices/
│   │   ├── IdempotencyCleanupService.cs
│   │   ├── MembershipExpirationService.cs
│   │   └── TrainingSessionCompletionService.cs
│   ├── Database/
│   │   └── AppDbContext.cs
│   ├── Extensions/
│   │   ├── EndpointExtensions.cs        # IEndpoint + MapEndpoints auto-discovery
│   │   ├── ResultExtensions.cs          # Typed error -> ProblemDetails mapping
│   │   ├── ServiceExtensions.cs
│   │   └── ValidationExtensions.cs
│   ├── Features/
│   │   ├── Accounts/
│   │   │   ├── Login/
│   │   │   ├── RegisterAndCreateMember/
│   │   │   └── RegisterTrainer/
│   │   ├── GymPlans/
│   │   │   ├── CreatePlan/
│   │   │   ├── DeletePlan/
│   │   │   ├── GetAllPlans/
│   │   │   ├── GetPlan/
│   │   │   ├── MigrateAndDeletePlan/
│   │   │   └── UpdatePlan/
│   │   ├── HealthChecks/
│   │   │   └── HealthCheck.cs
│   │   ├── Members/
│   │   │   ├── CreateMember/
│   │   │   ├── DeleteMember/
│   │   │   ├── GetAllMembers/
│   │   │   ├── GetMember/
│   │   │   └── UpdateMember/
│   │   ├── Memberships/
│   │   │   ├── CreateMembership/
│   │   │   ├── DeleteMembership/
│   │   │   ├── GetAllMembership/
│   │   │   ├── GetMembership/
│   │   │   └── UpdateMembership/
│   │   ├── MyProfile/
│   │   │   └── GetMyProfile/
│   │   └── TrainingSessions/
│   │       ├── CreateTrainingSession/
│   │       ├── DeleteTrainingSession/
│   │       ├── GetAllTrainingSessions/
│   │       ├── GetTrainingSession/
│   │       └── UpdateTrainingSession/
│   ├── Globals/
│   │   ├── GlobalExceptionHandler.cs
│   │   ├── GlobalIdempotencyFilter.cs
│   │   ├── GlobalUsings.cs
│   │   └── GlobalValidationFilter.cs
│   ├── Helpers/
│   │   ├── CacheTags.cs
│   │   ├── ClaimPrincipal.cs            # GetUserId() / GetRole() extensions
│   │   ├── Errors.cs                    # Typed FluentResults errors
│   │   ├── FluentResults.cs
│   │   └── PaginationHelper.cs
│   ├── Infrastructures/
│   │   ├── AuthAndAuthZ.cs
│   │   ├── DatabaseSeed.cs
│   │   ├── JwtSigningKeyProvider.cs     # Cached signing key / credentials
│   │   ├── RateLimiting.cs
│   │   └── Swagger.cs
│   ├── Models/
│   │   ├── GymPlan.cs
│   │   ├── IdempotencyRecord.cs
│   │   ├── JwtOptions.cs
│   │   ├── Member.cs
│   │   ├── Membership.cs
│   │   ├── Role.cs
│   │   ├── TrainingSession.cs
│   │   └── User.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── GymMe.csproj
│   └── Program.cs
├── dotnet-tools.json
├── GymMe.slnx
└── README.md

```

# Test Project (GymMe.Tests)


```text

GymMe.Tests (Project)
├── BackgroundServices/
│   └── IdempotencyCleanupServiceTests.cs
├── Extensions/
│   └── ValidationExtension.Tests.cs
├── Features/
│   ├── GymPlan/
│   │   └── CreatePlanHandlerTest.cs
│   └── TrainingSessions/
│       └── DeleteTrainingSessionHandlerTests.cs
├── Helpers/
│   ├── PaginationHelperTests.cs
│   └── TestDbHelper.cs
├── Models/
│   ├── MemberTests.cs
│   └── MembershipTests.cs
├── GlobalUsings.cs
└── GymMe.Tests.csproj


```

---


## 🚀 Tech Stack


* **Framework:** .NET 11 (Minimal APIs)
* **API Documentation:** Swagger / OpenAPI (Swashbuckle) with JWT Bearer UI Auto-Authorization & Auto `Idempotency-Key` Request Interceptor
* **Database & ORM:** SQLite + Entity Framework Core (with `ExecuteUpdateAsync`, `ExecuteDeleteAsync`, & Explicit Transactions)
* **Validation:** FluentValidation + Custom `IEndpointFilter` (`ValidationFilter<T>`) + Options DataAnnotations Validation (`ValidateDataAnnotations`)
* **Error Handling & Result Pattern:** FluentResults + Centralized `IExceptionHandler` (`ProblemDetails`)
* **Authentication & Authorization:** JWT Bearer Authentication, Role-Based Authorization Policies (`Admin`, `Trainer`, `Member`), & ASP.NET Core Identity Password Hashing
* **Idempotency & Resilience:** Custom `IEndpointFilter` (`IdempotencyFilter`) with SHA-256 Request Hashing & 24-Hour TTL Deduplication
* **Background Processing:** Hosted `BackgroundService` Workers with `PeriodicTimer` & `IServiceScopeFactory` (`IdempotencyCleanupService`, `MembershipExpirationService`, `TrainingSessionCompletionService`)
* **Health Checks:** ASP.NET Core Health Checks (`/health`, `/health/live`, `/health/ready`) with SQLite Connectivity Checks & HealthChecks UI Response Writer
* **Caching & Rate Limiting:** ASP.NET Core Output Caching (`CacheOutput` with Tag Eviction) & Built-in Rate Limiter Middleware (`FixedWindow` & `SlidingWindow` policies partitioned by User ID / IP)
* **Pagination:** Custom Keyset / Cursor-Based Pagination (`ToCursorPageAsync`)
* **Optimistic Concurrency Control:** `[ConcurrencyCheck]` Version Tokens
* **Testing & Tooling:** xUnit + In-Memory SQLite (`DataSource=:memory:`) + CSharpier Code Formatting
* **Architecture:** Vertical Slice Architecture (Feature-First)


---

## ✨ Core Features


* **Authentication, Seeding & Authorization:** Automatic startup seeding for the default `Admin` account (`SeedDatabaseAsync`), secure member and trainer registration, atomic member-plus-account onboarding (`RegisterAndCreateMember`), login, and JWT token issuance with role-based access control (`Admin`, `Trainer`, `Member`).
* **Gym Plans:** Full CRUD operations for membership plans with safety rules preventing deletion of active plans and transactional bulk plan migration (`Migrate&DeletePlan`).
* **Member Management & Self-Service Profile:** Complete member CRUD operations with integrated age and naming validation, cursor-based pagination, optimistic concurrency control (`[ConcurrencyCheck]`), and a self-service member profile endpoint (`GET /members/me`).
* **Memberships:** Full CRUD management for member subscriptions across fixed durations (`1`, `3`, `6`, or `12` months), active status tracking, and overlap protection preventing concurrent active memberships.
* **Training Sessions:** Trainer-authenticated session scheduling (`POST /session`) with automatic trainer ID resolution from JWT claims, active-membership verification, and time-window overlap detection for both trainers and members.
* **Rate Limiting & Caching:** Configurable endpoint rate limiting (`AuthStrictPolicy` fixed window for login, `ApiStandardPolicy` sliding window for read endpoints) partitioned by User ID or IP, paired with 30-second tag-based output caching and automatic cache invalidation on writes.
* **Resilience & Error Handling:** Centralized exception handling returning standardized RFC `ProblemDetails` responses alongside `FluentValidation` endpoint filters and reusable validation rules.


---

## 🛠️ Getting Started

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download) (.NET Core or compatible version)

### Running the Project

1. Clone the repository:
   ```bash
   git clone https://github.com/my-username/GymMe.git
   cd GymMe
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

---


  

