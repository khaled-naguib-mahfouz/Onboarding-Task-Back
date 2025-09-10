namespace Onboarding_Task.Interfaces
{
    public interface IUserServices
    {
        Task <int> CreateUser (User user);
     
        Task<User> GetUserById(string id);
        Task<int> UpdateUser(User ExistingUser, User UpdatedUser);

    }
}
