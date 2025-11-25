using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Users
{
    public class DeleteUserRequest : IRequest<int>
    {
        public int UserId { get; set; }
        public DeleteUserRequest(int userId)
        {
            UserId = userId;
        }

        private class DeleteUserRequestHandler : IRequestHandler<DeleteUserRequest, int>
        {
            private readonly ApplicationDbContext _context;

            public DeleteUserRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<int> Handle(DeleteUserRequest request, CancellationToken cancellationToken)
            {
                var userDB = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId) ??
                    throw new Exception("No se encontró el usuario");
                userDB.DeletedOn = DateTime.Now;
                _context.Users.Update(userDB);

                var assignedTasks = _context.UserTasks
                    .Include(x => x.Task)
                    .Where(x => !x.DeletedOn.HasValue && x.UserId == userDB.Id)
                    .ToList();

                assignedTasks.ForEach(at => at.DeletedOn = DateTime.Now);

                var tasksToDelete = assignedTasks.Select(x => x.Task).ToList();
                tasksToDelete.ForEach(t => t.DeletedOn = DateTime.Now);

                _context.UpdateRange(assignedTasks);
                _context.UpdateRange(tasksToDelete);                

                await _context.SaveChangesAsync();
                return userDB.Id;
            }
        }
    }
}
