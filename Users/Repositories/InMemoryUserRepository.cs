using Users.Models;

namespace Users.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        public User Create(User user)
        {
            if (_users.Any(u => u.Username == user.Username))
                throw new InvalidOperationException($"User '{user.Username}' already exists");

            _users.Add(user);
            return user; ;
        }

        public void Delete(string username)
        {
            var user = Get(username);
            _users.Remove(user);
        }

        public User Get(string username)
        {
            return _users.SingleOrDefault(u => u.Username == username)
               ?? throw new InvalidOperationException($"User '{username}' not found");
        }

        public IEnumerable<User> GetAll() => _users;

        public User Update(User user)
        {
            var existing = Get(user.Username);

            if (!string.IsNullOrEmpty(user.PasswordHash))
                existing.PasswordHash = user.PasswordHash;

            if (user.Status != default)
                existing.Status = user.Status;


            return existing;
        }
    }
}
