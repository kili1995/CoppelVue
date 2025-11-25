using CoppelVue.Application.Catalog.Tasks;
using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CoppelVue.Application.Catalog.Users
{
    public class UpdateUserTasksRequest : IRequest<int>
    {
        public int UserId { get; set; }
        public List<TaskDto> Tasks { get; set; }
        public UpdateUserTasksRequest(int userId, List<TaskDto> tasks)
        {
            UserId = userId;
            Tasks = tasks;
        }

        private class UpdateUserTaksRequestHandler : IRequestHandler<UpdateUserTasksRequest, int>
        {
            private readonly ApplicationDbContext _context;

            public UpdateUserTaksRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<int> Handle(UpdateUserTasksRequest request, CancellationToken cancellationToken)
            {
                var user = await _context.Users
                    .Include(x => x.AssignedTasks)
                    .FirstOrDefaultAsync(x => x.Id == request.UserId);

                var assignedTasksIds = user.AssignedTasks.Where(x => !x.DeletedOn.HasValue)
                    .Select(x => x.TaskId).ToList();

                //eliminar todas las asignaciones de esas tareas en caso de tenerlas
                //por si están asignadas a otros usuarios
                var userTasksToDeleteIfAreAssigned = await _context.UserTasks
                    .Where(x => request.Tasks.Select(y => y.Id).Contains(x.TaskId) && x.UserId != request.UserId).ToListAsync();

                foreach(var tToRemove in userTasksToDeleteIfAreAssigned)
                {
                    _context.UserTasks.Remove(tToRemove);                    
                }
                
                var newAssignedTasks = request.Tasks.Where(x => !assignedTasksIds.Contains(x.Id)).Select(x => x.Id).ToList();
                var tasksToDelete = assignedTasksIds.Where(x => !request.Tasks.Any(t => t.Id == x)).ToList();

                //agregar nuevas tareas
                var userTasksToAdd = newAssignedTasks.Select(x => new UserTask()
                {
                    TaskId = x,
                    UserId = request.UserId,
                });
                await _context.UserTasks.AddRangeAsync(userTasksToAdd);

                //eliminar tareas que ya no tiene asignadas
                var userTasksToDelete = await _context.UserTasks.Where(x => tasksToDelete.Contains(x.TaskId)).ToListAsync();
                userTasksToDelete.ForEach(x => x.DeletedOn = DateTime.Now);


                _context.UserTasks.RemoveRange(userTasksToDelete);
                await _context.SaveChangesAsync();

                return user.Id;
            }
        }
    }
}
