using CoppelVue.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Users
{
    public class GetAllUsersRequest : IRequest<List<UserDto>>
    {
        public GetAllUsersRequest() { }
        private class GetAllUsersRequestHandler : IRequestHandler<GetAllUsersRequest, List<UserDto>>
        {
            private readonly ApplicationDbContext _context;

            public GetAllUsersRequestHandler(ApplicationDbContext applicationDbContext)
            {
                _context = applicationDbContext;
            }

            public async Task<List<UserDto>> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
            {
                var activeUsers = _context.Users
                    .Include(u => u.AssignedTasks)
                        .ThenInclude(at => at.Task)
                    .Where(u => !u.DeletedOn.HasValue).ToList();
                return activeUsers.Adapt<List<UserDto>>();
            }
        }
    }
}
