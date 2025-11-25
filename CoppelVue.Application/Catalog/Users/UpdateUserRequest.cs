using CoppelVue.Data.Context;
using CoppelVue.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CoppelVue.Application.Catalog.Users
{
    public class UpdateUserRequest : IRequest<UserDto>
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public UpdateUserRequest(int id,string firstName, string lastName, DateTime? birthDate, string phoneNumber, string email, string address)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            BirthDate = birthDate;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
        }

        private class UpdateUserRequestHandler : IRequestHandler<UpdateUserRequest, UserDto>
        {
            private readonly ApplicationDbContext _context;

            public UpdateUserRequestHandler(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<UserDto> Handle(UpdateUserRequest request, CancellationToken cancellationToken)
            {
                User userDB = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id) ?? 
                    throw new Exception("No se encontró el usuario");
                userDB.Update(request.FirstName, request.LastName, request.BirthDate, request.PhoneNumber, request.Email, request.Address);
                _context.Users.Update(userDB);
                await _context.SaveChangesAsync();

                return userDB.Adapt<UserDto>();
            }
        }
    }
}
