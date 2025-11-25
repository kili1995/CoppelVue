using CoppelVue.Application.Catalog.Users;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;

namespace CoppelVue.Server.Controllers
{
    public class UsersController : BaseApiController
    {
        [HttpGet]
        [OpenApiOperation("GetAllActiveUsers", "")]
        public Task<List<UserDto>> GetAllUsersAsync()
        {
            return Mediator.Send(new GetAllUsersRequest());
        }

        [HttpGet("{userId:int}")]
        [OpenApiOperation("Get user's details by Id", "")]
        public Task<UserDto> GetUserByIdAsync(int userId)
        {
            return Mediator.Send(new GetUserRequest(userId));
        }

        [HttpPost]
        [OpenApiOperation("Create new user", "")]
        public Task<UserDto> CreateUserAsync(CreateUserRequest request) 
        {
            return Mediator.Send(request);
        }

        [HttpPut("{userId:int}")]
        [OpenApiOperation("Update User's details", "")]
        public Task<UserDto> UpdateUserAsync(UpdateUserRequest request)
        {
            return Mediator.Send(request);
        }

        [HttpDelete("{userId}")]
        [OpenApiOperation("Delete user by Id", "")]
        public Task<int> DeleteUserAsync(int userId)
        {
            return Mediator.Send(new DeleteUserRequest(userId));
        }

        [HttpPut("{userId:int}/updateTasks")]
        [OpenApiOperation("Update User's details", "")]
        public Task<int> UpdateUserTasksAsync(UpdateUserTasksRequest request)
        {
            return Mediator.Send(request);
        }
    }
}
