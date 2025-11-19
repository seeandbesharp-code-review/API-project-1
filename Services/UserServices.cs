using System.Text.Json;
using UserModel;
using Repository;
using Model;
namespace Services
{

    public class UserServices : IUserServices
    {
        IUserRepository _r;
        public UserServices(IUserRepository i)
        {
            _r = i;
        }

        public IEnumerable<User> GetUsers()
        {
            return _r.GetUsers();
        }
        public User? GetUserById(int id)
        {
            return _r.GetUserById(id);
        }

        public User AddNewUser(User user)
        {
            PasswordService p = new PasswordService();
            PassWord d = p.GetStrengthByPassword(user.Password);
            user.Password.Strength = d.Strength;
            if (d.Strength >= 1)
            {
                return _r.AddNewUser(user);
            }
            return null;
        }

        public User? Login(User value)
        {
            return _r.Login(value);
        }
        public User Update(int id, User value)
        {
            PasswordService p = new PasswordService();
            PassWord d = p.GetStrengthByPassword(value.Password);
            value.Password.Strength = d.Strength;
            if (d.Strength >= 1)
            {
                return _r.Update(id, value);
            }
            return null;
        }
        public void Delete(int id)
        {
            _r.Delete(id);
        }

    }
}
