using FluentValidation;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Domain.Common;

namespace OrderManagement.Application.Common.Validation;

internal sealed class ValidationCommandHandlerDecorator<TCommand, TResult>(
    IEnumerable<IValidator<TCommand>> validators,
    ICommandHandler<TCommand, TResult> inner)
    : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, command, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        return await inner.HandleAsync(command, cancellationToken);
    }
}

internal sealed class ValidationCommandHandlerDecorator<TCommand>(
    IEnumerable<IValidator<TCommand>> validators,
    ICommandHandler<TCommand> inner)
    : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    public async Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, command, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        return await inner.HandleAsync(command, cancellationToken);
    }
}

internal sealed class ValidationQueryHandlerDecorator<TQuery, TResult>(
    IEnumerable<IValidator<TQuery>> validators,
    IQueryHandler<TQuery, TResult> inner)
    : IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, query, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        return await inner.HandleAsync(query, cancellationToken);
    }
}
