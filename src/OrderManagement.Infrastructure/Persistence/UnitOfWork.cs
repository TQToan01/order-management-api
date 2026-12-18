using Microsoft.EntityFrameworkCore;
using Npgsql;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Common.Exceptions;

namespace OrderManagement.Infrastructure.Persistence;

/// <summary>Commits the request's changes in a single database transaction (EF Core wraps SaveChanges in one).</summary>
internal sealed class UnitOfWork(OrderManagementDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException(
                ConflictException.ConcurrencyCode,
                "The data was modified by another request. Reload and retry the operation.",
                exception);
        }
        catch (DbUpdateException exception) when (HasSqlState(exception, PostgresErrorCodes.UniqueViolation))
        {
            throw new ConflictException(
                ConflictException.UniqueViolationCode,
                "A record with the same unique value already exists.",
                exception);
        }
        catch (DbUpdateException exception) when (HasSqlState(exception, PostgresErrorCodes.ForeignKeyViolation))
        {
            throw new ConflictException(
                ConflictException.ReferenceViolationCode,
                "The operation conflicts with related data that was changed concurrently.",
                exception);
        }
    }

    private static bool HasSqlState(DbUpdateException exception, string sqlState) =>
        exception.InnerException is PostgresException postgresException && postgresException.SqlState == sqlState;
}
