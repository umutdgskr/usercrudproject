using MediatR;

namespace UserCRUD.Application.Features.AppUsers.Commands.DeleteAppUser;

public class DeleteAppUserCommand : IRequest<bool>
{
    public Guid Id { get; set; }

    public DeleteAppUserCommand(Guid id)
    {
        Id = id;
    }
}