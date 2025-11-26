using System.Text.Json;
using UserModel;
using Repository;
using Model;
namespace Services
{

    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;
        public UserServices(IUserRepository i)
        {
            _userRepository = i;
        }

        public IEnumerable<User> GetUsers()
        {
            return _userRepository.GetUsers();
        }
        public User? GetUserById(int id)
        {
            return _userRepository.GetUserById(id);
        }

        public User AddNewUser(User user)
        {
            PasswordService passwordService = new PasswordService();
            PassWord passwordResult = passwordService.getStrengthByPassword(user.Password);
            user.Password.Strength = passwordResult.Strength;
            if (passwordResult.Strength >= 2)
            {
                return _userRepository.AddNewUser(user);
            }
            return null;
        }

        public User? Login(User value)
        {
            return _userRepository.Login(value);
        }
        public User update(int id, User value)
        {
            PasswordService passwordService = new PasswordService();
            PassWord passwordResult = passwordService.getStrengthByPassword(value.Password);
            value.Password.Strength = passwordResult.Strength;
            if (passwordResult.Strength >= 2)
            {
                return _userRepository.update(id, value);
            }
            return null;
        }
        public void Delete(int id)
        {
            _userRepository.Delete(id);
        }

    }
}
