using Users.Models;
using Microsoft.EntityFrameworkCore;
using Users.Data;

namespace Users.Repositories
{
    public class PostgresUserRepository : IUserRepository
    {
        private readonly UsersDbContext _db;

        public PostgresUserRepository(UsersDbContext db)
        {
            _db = db;
        }

        public User Create(User user)
        {
            if (_db.Users.Any(u => u.Username == user.Username))
                throw new InvalidOperationException($"User '{user.Username}' already exists");

            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public void Delete(string username)
        {
            var user = Get(username);
            _db.Users.Remove(user);
            _db.SaveChanges();
        }

        public User Get(string username)
        {
            var user = _db.Users.SingleOrDefault(u => u.Username == username);
            if (user == null) throw new InvalidOperationException($"User '{username}' not found");
            return user;
        }

        public IEnumerable<User> GetAll()
        {
            return _db.Users.ToList();
        }

        public User Update(User user)
        {
            var existing = Get(user.Username);

            if (!string.IsNullOrEmpty(user.PasswordHash))
                existing.PasswordHash = user.PasswordHash;

            if (user.Status != default)
                existing.Status = user.Status;

            _db.SaveChanges();
            return existing;
        }
    }
}
