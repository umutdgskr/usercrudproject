using MediatR;
using UserCRUD.Application.Interfaces;
using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Features.AppUsers.Queries.GetAllAppUsers;

public class GetAllAppUsersQueryHandler
    : IRequestHandler<GetAllAppUsersQuery, List<AppUser>>
{
    private readonly IAppUserRepository _appUserRepository;

    public GetAllAppUsersQueryHandler(IAppUserRepository appUserRepository)
    {
        _appUserRepository = appUserRepository;
    }

    public async Task<List<AppUser>> Handle(
        GetAllAppUsersQuery request,
        CancellationToken cancellationToken)
    {
        return await _appUserRepository.GetAllAsync();
    }
}