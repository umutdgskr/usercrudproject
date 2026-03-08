using MediatR;
using UserCRUD.Application.Interfaces;

namespace UserCRUD.Application.Features.AppUsers.Commands.UpdateAppUser;

public class UpdateAppUserCommandHandler 
    : IRequestHandler<UpdateAppUserCommand, bool>
{
    private readonly IAppUserRepository _appUserRepository;

    public UpdateAppUserCommandHandler(IAppUserRepository appUserRepository)
    {
        _appUserRepository = appUserRepository;
    }

    public async Task<bool> Handle(
        UpdateAppUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _appUserRepository.GetByIdAsync(request.Id);

        if (user == null)
            return false;

        user.SetUsername(request.Username);
        user.SetEmail(request.Email);

        await _appUserRepository.UpdateAsync(user);

        return true;
    }
}