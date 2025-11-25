using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class DeleteTaskRequest : IRequest<int>
    {
        public int Id { get; set; }
        public DeleteTaskRequest(int id)
        {
            Id = id;
        }

        private class DeleteTaskRequestHandler : IRequestHandler<DeleteTaskRequest, int>
        {
            private readonly ApplicationDbContext _context;

            public DeleteTaskRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<int> Handle(DeleteTaskRequest request, CancellationToken cancellationToken)
            {
                var entityDB = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id) ??
                    throw new Exception("No se encontró la tarea");
                entityDB.DeletedOn = DateTime.Now;
                _context.Tasks.Update(entityDB);
                await _context.SaveChangesAsync();
                return entityDB.Id;
            }
        }
    }
}
