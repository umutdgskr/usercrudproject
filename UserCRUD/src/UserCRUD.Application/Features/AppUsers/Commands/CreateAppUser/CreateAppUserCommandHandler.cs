using MediatR;
using UserCRUD.Application.Interfaces;
using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Features.AppUsers.Commands.CreateAppUser;

public class CreateAppUserCommandHandler 
    : IRequestHandler<CreateAppUserCommand, Guid>
{
    private readonly IAppUserRepository _appUserRepository;

    public CreateAppUserCommandHandler(IAppUserRepository appUserRepository)
    {
        _appUserRepository = appUserRepository;
    }

    public async Task<Guid> Handle(
        CreateAppUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = new AppUser(
            request.Username,
            request.Email,
            request.Password
        );

        await _appUserRepository.AddAsync(user);

        return user.Id;
    }
}