using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.TaskStatuses
{
    public class GetAllTaskStatusesRequest : IRequest<List<TaskStatusDto>>
    {
        public GetAllTaskStatusesRequest() { }

        private class GetAllTaskStatusesRequestHandler : IRequestHandler<GetAllTaskStatusesRequest, List<TaskStatusDto>>
        {
            private readonly ApplicationDbContext _context;

            public GetAllTaskStatusesRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<List<TaskStatusDto>> Handle(GetAllTaskStatusesRequest request, CancellationToken cancellationToken)
            {
                var statuses = await _context.TaskStatuses.ToListAsync();
                return statuses.Adapt<List<TaskStatusDto>>();
            }
        }
    }
}
