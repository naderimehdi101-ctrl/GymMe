# GymMe 🏋️‍♂️

A modern backend API for gym management built with **.NET Core Minimal APIs**, **Entity Framework Core**, **FluentValidation**, and a clean **Vertical Slices (Feature-First) Architecture**.

---

## 📂 Project Directory Structure

```text

GYMME (Solution)
├── GymMe (Project)
│   ├── BackgroundServices/
│   │   ├── IdempotencyCleanUp.cs
│   │   ├── MembershipExpirationService.cs
│   │   └── TrainingSessionCompletionService.cs
│   ├── Database/
│   │   └── AppDbContext.cs
│   ├── Extensions/
│   │   ├── EndpointExtensions.cs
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
│   │   │   ├── GetAllMember/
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
│   │       └── CreateTrainingSession/
│   ├── Globals/
│   │   ├── GlobalExceptionHandler.cs
│   │   ├── GlobalIdempotencyFilter.cs
│   │   ├── GlobalUsings.cs
│   │   └── GlobalValidationFilter.cs
│   ├── Helpers/
│   │   ├── CacheTags.cs
│   │   ├── FluentResults.cs
│   │   └── PaginationHelper.cs
│   ├── Infrastructures/
│   │   ├── AuthAndAuthZ.cs
│   │   ├── DatabaseSeed.cs
│   │   ├── RateLimiting.cs
│   │   └── Swagger.cs
│   ├── Models/
│   │   ├── GymPlan.cs
│   │   ├── IdempotencyRecord.cs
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
├── GymMe.Tests (Project)
│   ├── BackgroundServices/
│   │   └── IdempotencyCleanUpServiceTests.cs
│   ├── Extensions/
│   │   └── ValidationExtension.Tests.cs
│   ├── Features/
│   │   └── GymPlan/
│   │       └── CreatePlanHandlerTest.cs
│   ├── Helpers/
│   │   ├── PaginationHelperTests.cs
│   │   └── TestDbHelper.cs
│   ├── Models/
│   │   ├── MemberTests.cs
│   │   └── MembershipTests.cs
│   ├── GlobalUsings.cs
│   └── GymMe.Tests.csproj
├── dotnet-tools.json
├── GymMe.slnx
└── README.md





```

---


## 🚀 Tech Stack

* **Framework:** .NET (Minimal APIs)
* **API Documentation:** Swagger / OpenAPI (Swashbuckle) with JWT Bearer UI Auto-Authorization
* **Database & ORM:** SQLite + Entity Framework Core (with `ExecuteUpdateAsync` & Explicit Transactions)
* **Validation:** FluentValidation + Custom `IEndpointFilter` (`ValidationFilter<T>`)
* **Error Handling & Result Pattern:** FluentResults + Centralized `IExceptionHandler` (`ProblemDetails`)
* **Authentication & Authorization:** JWT Bearer Authentication, Role-Based Authorization Policies (`Admin`, `Trainer`, `Member`), & ASP.NET Core Identity Password Hashing
* **Caching & Rate Limiting:** ASP.NET Core Output Caching (`CacheOutput`) & Built-in Rate Limiter Middleware (`FixedWindow` & `SlidingWindow` policies partitioned by User ID / IP)
* **Pagination:** Custom Keyset / Cursor-Based Pagination (`ToCursorPageAsync`)
* **Optimistic Concurrency Control:** `[ConcurrencyCheck]` Version Tokens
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


  

