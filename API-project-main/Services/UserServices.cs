using System.Text.Json;
using Repository;
using Model;
using Repository.Models;
namespace Services
{


    public class UserServices : IUserServices
    {
        IUserRepository _r;
        public UserServices(IUserRepository i)
        {
            _r = i;
        }
        public  async Task<IEnumerable<User>> GetUsers()
        {
            return await _r.GetUsers();
        }
        public async Task<User?> GetUserById(int id)
        {
            return await _r.GetUserById(id);
        }

        public async Task<User> AddNewUser(User user)
        {
            PasswordService p = new PasswordService();
            PassWord pp=new PassWord();
            pp.Password = user.Password;
            pp.Strength = 0;
            PassWord d = p.getStrengthByPassword(pp);
            if (d.Strength >= 2)
            {
                return await _r.AddNewUser(user);
            }
            return null;
        }

        public async Task<User?> Login(User value)
        {
            return await _r.Login(value);
        }
        public async Task<User> update(int id, User user)
        {
            PasswordService p = new PasswordService();
            PassWord pp = new PassWord();
            pp.Password = user.Password;
            pp.Strength = 0;
            PassWord d = p.getStrengthByPassword(pp);
            if (d.Strength >= 2)
            {
                return await _r.update(id, user);
            }
            return null;
        }
        public void Delete(int id)
        {
            _r.Delete(id);
        }

    }
}
