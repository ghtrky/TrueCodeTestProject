using MediatR;

namespace UserApi.Commands.LogoutUser;

public record LogoutUserCommand(string Token) : IRequest<bool>;
