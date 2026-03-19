using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? GetById(Guid id);
        User Create(User user);
        User? Update(Guid id, User user);
        bool Delete(Guid id);
    }

    public class UserService : IUserService
    {
        private static readonly List<User> _users = new()
        {
            new User { Id = Guid.NewGuid(), Name = "John Doe", Email = "john@example.com", Role = "Admin" },
            new User { Id = Guid.NewGuid(), Name = "Jane Smith", Email = "jane@example.com", Role = "User" }
        };

        public IEnumerable<User> GetAll() => _users;

        public User? GetById(Guid id) => _users.FirstOrDefault(u => u.Id == id);

        public User Create(User user)
        {
            user.Id = Guid.NewGuid();
            _users.Add(user);
            return user;
        }

        public User? Update(Guid id, User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null) return null;

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;

            return existingUser;
        }

        public bool Delete(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;
            _users.Remove(user);
            return true;
        }
    }
}
