using MediatR;
using UserCRUD.Application.Interfaces;

namespace UserCRUD.Application.Features.AppUsers.Commands.DeleteAppUser;

public class DeleteAppUserCommandHandler 
    : IRequestHandler<DeleteAppUserCommand, bool>
{
    private readonly IAppUserRepository _appUserRepository;

    public DeleteAppUserCommandHandler(IAppUserRepository appUserRepository)
    {
        _appUserRepository = appUserRepository;
    }

    public async Task<bool> Handle(
        DeleteAppUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _appUserRepository.GetByIdAsync(request.Id);

        if (user == null)
            return false;

        await _appUserRepository.DeleteAsync(user);

        return true;
    }
}