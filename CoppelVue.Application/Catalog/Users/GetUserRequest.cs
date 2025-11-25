using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Users
{
    public class GetUserRequest : IRequest<UserDto>
    {
        public int Id { get; set; }
        public GetUserRequest(int id)
        {
            Id = id;
        }

        private class GetUserRequestHandler : IRequestHandler<GetUserRequest, UserDto>
        {
            private readonly ApplicationDbContext _context;

            public GetUserRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<UserDto> Handle(GetUserRequest request, CancellationToken cancellationToken)
            {
                User user = await _context.Users
                    .Include(u => u.AssignedTasks)
                        .ThenInclude(at => at.Task)
                            .ThenInclude(t => t.TaskStatus)
                    .FirstOrDefaultAsync(x => x.Id == request.Id) ??
                    throw new Exception("No se encontró el usuario");
                return user.Adapt<UserDto>();
            }
        }
    }
}
