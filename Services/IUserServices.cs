using UserModel;

namespace Services
{
    public interface IUserServices
    {
        User AddNewUser(User user);
        void Delete(int id);
        User? GetUserById(int id);
        IEnumerable<User> GetUsers();
        User? Login(User value);
        User Update(int id, User value);
    }
}