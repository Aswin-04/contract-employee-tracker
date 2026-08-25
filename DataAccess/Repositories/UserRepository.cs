using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Exceptions;

namespace DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CETDbContext _dbContext;

        public UserRepository(CETDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public User? ValidateUser(string email, string password)
        {
            return _dbContext.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public void RegisterUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
        }

        public User? GetUser(string email)
        {
            return _dbContext.Users.FirstOrDefault(u => u.Email == email);
        }

        public void UpdateUser(User updatedUser)
        {
            ArgumentNullException.ThrowIfNull(updatedUser);

            User? user = _dbContext.Users.Find(updatedUser.UserId);

            if (user is null)
                throw new UserNotFoundException(
                    $"User with Id {updatedUser.UserId} was not found.");

            user.FirstName = updatedUser.FirstName;
            user.LastName = updatedUser.LastName;
            user.Password = updatedUser.Password;

            _dbContext.SaveChanges();
        }
    }
}
