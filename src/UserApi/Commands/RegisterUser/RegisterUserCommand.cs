using MediatR;
using UserApi.DTOs;

namespace UserApi.Commands.RegisterUser;

public record RegisterUserCommand(string Name, string Password) : IRequest<AuthResultDto>;
