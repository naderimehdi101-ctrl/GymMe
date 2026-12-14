
using GymMe.Features.Memberships.GetAllMembership;

namespace GymMe.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapAppEndpoints(this IEndpointRouteBuilder app)
    {
        // Account Endpoints
        app.MapRegisterAndCreateMemberEndpoint();
        app.MapRegisterTrainerEndpoint();
        app.MapLoginEndpoint();

        // Gymplan Endpoints
        app.MapCreatePlanEndpoint();
        app.MapDeletePlanEndpoint();
        app.MapGetAllPlansEndpoint();
        app.MapGetPlanEndpoint();
        app.MapUpdatePlanEndpoint();
        app.MapMigrateAndDeletePlanEndpoint();

        // Member Endpoints
        app.MapCreateMemberEndpoint();
        app.MapDeleteMemberEndpoint();
        app.MapGetAllMembersEndpoint();
        app.MapGetMemberEndpoint();
        app.MapUpdateMemberEndpoint();

        // Membership Endpoints
        app.MapCreateMembershipEndpoint();
        app.MapDeleteMembershipEndpoint();
        app.MapGetMembershipEndpoint();
        app.MapGetAllMembershipEndpoint();
        app.MapUpdateMembershipEndpoint();

        // Training Sessions Endpoints
        app.MapCreateTrainingSessionEndpoint();
        app.MapGetTrainingSessionEndpoint();
        app.MapGetAllTrainingSessionEndpoint();
        app.MapDeleteTrainingSessionEndpoint();
        app.MapUpdateTrainingSessionEndpoint();


        // My Profile Endpoints
        app.MapGetMyProfileEndpoint();

        return app;
    }
}