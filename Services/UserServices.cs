using System.Text.Json;
using UserModel;
using Repository;
using Model;
namespace Services
{


    public class UserServices
    {
        UserRepository r=new UserRepository();
        public IEnumerable<User> GetUsers()
        {
            return r.GetUsers();
        }
        public User? GetUserById(int id)
        {
            return r.GetUserById(id);
        }

        public User AddNewUser(User user)
        {
            PasswordService p = new PasswordService();
            PassWord d = p.getStrengthByPassword(user.Password);
            user.Password.Strength = d.Strength;
            if(d.Strength>=2)
            {
                return r.AddNewUser(user);
            }
            return null;
        }

        public User? Login(User value)
        {
            return r.Login(value);
        }
        public User update(int id, User value)
        {
            PasswordService p = new PasswordService();
            PassWord d = p.getStrengthByPassword(value.Password);
            value.Password.Strength = d.Strength;
            if (d.Strength >=2)
            {
                return r.update(id,value);
            }
            return null;
        }
        public void Delete(int id)
        {
           r.Delete(id);
        }

    }
}
