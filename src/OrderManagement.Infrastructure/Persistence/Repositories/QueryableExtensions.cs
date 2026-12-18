using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common.Paging;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

internal static class QueryableExtensions
{
    public const string LikeEscapeCharacter = "\\";

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<T>(items, page, pageSize, totalCount);
    }

    /// <summary>Builds a "contains" LIKE pattern in which user-supplied wildcards are matched literally.</summary>
    public static string ToContainsPattern(this string value)
    {
        var escaped = value
            .Replace(LikeEscapeCharacter, LikeEscapeCharacter + LikeEscapeCharacter, StringComparison.Ordinal)
            .Replace("%", LikeEscapeCharacter + "%", StringComparison.Ordinal)
            .Replace("_", LikeEscapeCharacter + "_", StringComparison.Ordinal);
        return $"%{escaped}%";
    }
}
