

using Microsoft.EntityFrameworkCore;
using Onboarding_Task.Models;

namespace Onboarding_Task.Services
{
    public class UserServices : IUserServices
    {
        private readonly AppDBContext _context;

        public UserServices(AppDBContext context)
        {
            _context = context;
        }
        public async Task<int> CreateUser(User user)
        {
           user.Id = Guid.NewGuid().ToString();

        _context.Users.Add(user);
            return await _context.SaveChangesAsync();
        }

        public async Task<User> GetUserById(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<int> UpdateUser(User existingUser, User updatedUser)
        {
            existingUser.ArFirst = updatedUser.ArFirst;
            existingUser.ArSecond = updatedUser.ArSecond;
            existingUser.ArMiddle = updatedUser.ArMiddle;
            existingUser.ArLast = updatedUser.ArLast;

            existingUser.EnFirst = updatedUser.EnFirst;
            existingUser.EnSecond = updatedUser.EnSecond;
            existingUser.EnMiddle = updatedUser.EnMiddle;
            existingUser.EnLast = updatedUser.EnLast;

            existingUser.Email = updatedUser.Email;
            existingUser.CountryCode = updatedUser.CountryCode;
            existingUser.Phone = updatedUser.Phone;
            existingUser.BirthDate = updatedUser.BirthDate;
            existingUser.NationalId = updatedUser.NationalId;
            existingUser.JobNumber = updatedUser.JobNumber;

            existingUser.Gender = updatedUser.Gender;
            existingUser.MaritalStatus = updatedUser.MaritalStatus;

            existingUser.AddressAr = updatedUser.AddressAr;
            existingUser.AddressEn = updatedUser.AddressEn;

            return await _context.SaveChangesAsync();
        }

    }
}
