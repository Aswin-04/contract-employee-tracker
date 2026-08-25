using DataAccess.Entities;

namespace DataAccess.Repositories
{
    public interface IUserRepository
    {
        User? ValidateUser(string email, string password);
        void RegisterUser(User user);
        User? GetUser(string email);
        void UpdateUser(User user);
    }
}
