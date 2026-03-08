using MediatR;
using UserCRUD.Application.Interfaces;
using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Features.AppUsers.Queries.GetAppUserById;

public class GetAppUserByIdQueryHandler 
    : IRequestHandler<GetAppUserByIdQuery, AppUser>
{
    private readonly IAppUserRepository _appUserRepository;

    public GetAppUserByIdQueryHandler(IAppUserRepository appUserRepository)
    {
        _appUserRepository = appUserRepository;
    }

    public async Task<AppUser> Handle(
        GetAppUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _appUserRepository.GetByIdAsync(request.Id);
    }
}