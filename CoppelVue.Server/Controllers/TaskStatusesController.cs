using CoppelVue.Application.Catalog.TaskStatuses;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace CoppelVue.Server.Controllers
{
    public class TaskStatusesController : BaseApiController
    {
        [HttpGet]
        [OpenApiOperation("Get all task statuses")]
        public Task<List<TaskStatusDto>> GetAllAsync()
        {
            return Mediator.Send(new GetAllTaskStatusesRequest());
        }
    }
}
