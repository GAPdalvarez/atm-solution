using MediatR;

namespace ATM.Shared;

public interface ICommand<out TResponse> : IRequest<TResponse>;
