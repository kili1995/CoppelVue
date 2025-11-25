using CoppelVue.Data.Context;
using CoppelVue.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace CoppelVue.Application.Catalog.Users
{
    public class CreateUserRequest : IRequest<UserDto>
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public CreateUserRequest(string firstName, string lastName, DateTime? birthDate, string phoneNumber, string email, string address)
        {
            FirstName = firstName;
            LastName = lastName;
            BirthDate = birthDate;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
        }

        private class CreateUserRequestHandler : IRequestHandler<CreateUserRequest, UserDto>
        {
            private readonly ApplicationDbContext _context;

            public CreateUserRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<UserDto> Handle(CreateUserRequest request, CancellationToken cancellationToken)
            {
                User newUser = new()
                {
                    Address = request.Address,
                    BirthDate = request.BirthDate,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    PhoneNumber = request.PhoneNumber
                };
                var newUserEntity = await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();
                return newUserEntity.Entity.Adapt<UserDto>();
            }
        }
    }
}
