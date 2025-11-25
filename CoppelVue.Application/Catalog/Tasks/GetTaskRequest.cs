using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class GetTaskRequest : IRequest<TaskDto>
    {
        public int Id { get; set; }
        public GetTaskRequest(int id)
        {
            Id = id;
        }

        private class GetTaskRequestHandler : IRequestHandler<GetTaskRequest, TaskDto>
        {
            private readonly ApplicationDbContext _context;

            public GetTaskRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<TaskDto> Handle(GetTaskRequest request, CancellationToken cancellationToken)
            {
                var entity = await _context.Tasks
                    .Include(x => x.TaskStatus)
                    .FirstOrDefaultAsync(x => x.Id == request.Id) ??
                    throw new Exception("No se encontró la tarea");
                return entity.Adapt<TaskDto>();
            }
        }
    }
}
