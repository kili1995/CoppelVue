using System.ComponentModel.DataAnnotations;

namespace CoppelVue.Application.Catalog.Tasks
{
    public class CreateTaskRequest : IRequest<TaskDto>
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int StatusId { get; set; }

        public CreateTaskRequest(string title, string description, DateTime date, int statusId)
        {
            Title = title;
            Description = description;
            Date = date;
            StatusId = statusId;
        }

        private class CreateTaskRequestHandler : IRequestHandler<CreateTaskRequest, TaskDto>
        {
            private readonly ApplicationDbContext _context;

            public CreateTaskRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<TaskDto> Handle(CreateTaskRequest request, CancellationToken cancellationToken)
            {
                Data.Models.Task newTask = new()
                {
                    Date = request.Date,
                    Description = request.Description,
                    Title = request.Title,
                    TaskStatusId = request.StatusId
                };
                var newEntity = await _context.Tasks.AddAsync(newTask);
                await _context.SaveChangesAsync();
                return newEntity.Entity.Adapt<TaskDto>();
            }
        }
    }
}
