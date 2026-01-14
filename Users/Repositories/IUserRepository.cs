using Users.Models;

namespace Users.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User Get(string username);
        User Create(User user);
        User Update(User user);
        void Delete(string username);
    }
}
