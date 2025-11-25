using CoppelVue.Application.Catalog.Tasks;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace CoppelVue.Server.Controllers
{
    public class TasksController : BaseApiController
    {
        [HttpGet]
        [OpenApiOperation("Get all active Tasks", "")]
        public Task<List<TaskDto>> GetAllTasksAsync()
        {
            return Mediator.Send(new GetAllTasksRequest());
        }

        [HttpGet("{TaskId:int}")]
        [OpenApiOperation("Get Task's details by Id", "")]
        public Task<TaskDto> GetTaskByIdAsync(int TaskId)
        {
            return Mediator.Send(new GetTaskRequest(TaskId));
        }

        [HttpPost]
        [OpenApiOperation("Create new Task", "")]
        public Task<TaskDto> CreateTaskAsync(CreateTaskRequest request) 
        {
            return Mediator.Send(request);
        }

        [HttpPut("{TaskId:int}")]
        [OpenApiOperation("Update Task's details", "")]
        public Task<TaskDto> UpdateTaskAsync(UpdateTaskRequest request)
        {
            return Mediator.Send(request);
        }

        [HttpDelete("{TaskId}")]
        [OpenApiOperation("Delete Task by Id", "")]
        public Task<int> DeleteTaskAsync(int TaskId)
        {
            return Mediator.Send(new DeleteTaskRequest(TaskId));
        }
    }
}
