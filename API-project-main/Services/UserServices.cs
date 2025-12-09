using System.Text.Json;
using Repository;
using Model;
using Repository.Models;
namespace Services
{


    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;
        public UserServices(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public  async Task<IEnumerable<User>> GetUsers()
        {
            return await _userRepository.GetUsers();
        }
        public async Task<User?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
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
                return await _userRepository.AddNewUser(user);
            }
            return null;
        }

        public async Task<User?> Login(User value)
        {
            return await _userRepository.Login(value);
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
                return await _userRepository.update(id, user);
            }
            return null;
        }
        public void Delete(int id)
        {
            _userRepository.Delete(id);
        }

    }
}
