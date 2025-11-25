using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.UserTasks
{
    public class GetUsersTaksRequest : IRequest<List<UserTaskDto>>
    {
        private class GetUsersTaksRequestHandler : IRequestHandler<GetUsersTaksRequest, List<UserTaskDto>>
        {
            private readonly ApplicationDbContext _context;

            public GetUsersTaksRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<List<UserTaskDto>> Handle(GetUsersTaksRequest request, CancellationToken cancellationToken)
            {
                var usersTaks = await _context.UserTasks
                    .Include(ut => ut.Task)
                    .Where(x => !x.DeletedOn.HasValue)
                    .ToListAsync();
                return usersTaks.Adapt<List<UserTaskDto>>();
            }
        }
    }
}
