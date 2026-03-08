using MediatR;

namespace UserCRUD.Application.Features.AppUsers.Commands.CreateAppUser;

public class CreateAppUserCommand : IRequest<Guid>
{
    public string Username { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }
}