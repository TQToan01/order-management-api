namespace OrderManagement.Application.Abstractions.Messaging;

/// <summary>Marker for a state-changing request that produces a <typeparamref name="TResult"/>.</summary>
public interface ICommand<TResult>
{
}

/// <summary>Marker for a state-changing request that produces no value.</summary>
public interface ICommand
{
}
