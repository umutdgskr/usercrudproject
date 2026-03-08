using MediatR;
using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Features.AppUsers.Queries.GetAllAppUsers;

public class GetAllAppUsersQuery : IRequest<List<AppUser>>
{
}