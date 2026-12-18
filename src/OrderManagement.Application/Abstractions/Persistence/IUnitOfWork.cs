namespace OrderManagement.Application.Abstractions.Persistence;

/// <summary>Commits all pending changes of the current request atomically.</summary>
public interface IUnitOfWork
{
    /// <exception cref="Common.Exceptions.ConflictException">
    /// A concurrent update or a uniqueness/reference constraint prevented the commit.
    /// </exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
