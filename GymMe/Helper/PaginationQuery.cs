
namespace GymMe.Helpers;

public sealed record PaginationQuery(
    int? LastId = null,
    int PageSize = 20
);
