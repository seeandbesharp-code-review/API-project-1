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
        User update(int id, User value);
    }
}