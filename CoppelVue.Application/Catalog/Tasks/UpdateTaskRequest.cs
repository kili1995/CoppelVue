using CoppelVue.Data.Context;
using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class UpdateTaskRequest : IRequest<TaskDto>
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int StatusId { get; set; }

        public UpdateTaskRequest(int id,string title, string description, DateTime date, int statusId)
        {
            Id = id;
            Title = title;
            Description = description;
            Date = date;
            StatusId = statusId;
        }

        private class UpdateTaskRequestHandler : IRequestHandler<UpdateTaskRequest, TaskDto>
        {
            private readonly ApplicationDbContext _context;

            public UpdateTaskRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<TaskDto> Handle(UpdateTaskRequest request, CancellationToken cancellationToken)
            {
                Data.Models.Task entity = await _context.Tasks.FirstOrDefaultAsync(e => e.Id == request.Id) ?? 
                    throw new Exception("No se encontró la tarea");
                entity.Update(request.Date, request.Title, request.Description, request.StatusId);
                _context.Tasks.Update(entity);
                await _context.SaveChangesAsync();

                return entity.Adapt<TaskDto>();
            }
        }
    }
}
