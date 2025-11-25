using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class GetAllTasksRequest : IRequest<List<TaskDto>>
    {
        public GetAllTasksRequest() { }
        private class GetAllTasksHandler : IRequestHandler<GetAllTasksRequest, List<TaskDto>>
        {
            private readonly ApplicationDbContext _context;

            public GetAllTasksHandler(ApplicationDbContext applicationDbContext)
            {
                _context = applicationDbContext;
            }

            public async Task<List<TaskDto>> Handle(GetAllTasksRequest request, CancellationToken cancellationToken)
            {
                var allActive = _context.Tasks
                    .Include(t => t.TaskStatus)
                    .Where(u => !u.DeletedOn.HasValue).ToList();
                return allActive.Adapt<List<TaskDto>>();
            }
        }
    }
}
