using MediatR;

namespace UserCRUD.Application.Features.AppUsers.Commands.UpdateAppUser;

public class UpdateAppUserCommand : IRequest<bool>
{
    public Guid Id { get; set; }

    public string Username { get; set; }

    public string Email { get; set; }
}