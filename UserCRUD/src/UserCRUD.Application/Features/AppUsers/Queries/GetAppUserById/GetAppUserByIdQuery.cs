using MediatR;
using UserCRUD.Domain.Entities;

namespace UserCRUD.Application.Features.AppUsers.Queries.GetAppUserById;

public class GetAppUserByIdQuery : IRequest<AppUser>
{
    public Guid Id { get; set; }

    public GetAppUserByIdQuery(Guid id)
    {
        Id = id;
    }
}