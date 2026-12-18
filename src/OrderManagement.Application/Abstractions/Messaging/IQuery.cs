namespace OrderManagement.Application.Abstractions.Messaging;

/// <summary>Marker for a read-only request that produces a <typeparamref name="TResult"/>.</summary>
public interface IQuery<TResult>
{
}
