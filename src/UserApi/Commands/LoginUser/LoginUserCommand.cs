using MediatR;
using UserApi.DTOs;

namespace UserApi.Commands.LoginUser;

public record LoginUserCommand(string Name, string Password) : IRequest<AuthResultDto>;
