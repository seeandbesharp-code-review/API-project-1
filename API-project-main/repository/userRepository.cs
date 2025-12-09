using Microsoft.EntityFrameworkCore;
using Repository.Models;
using System.Collections.Specialized;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly myDBContext _dbContext;
        public UserRepository(myDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<User>> GetUsers()
        {
            return await _dbContext.Users.ToListAsync();
        }

        public async  Task<User?> GetUserById(int id)
        {
            return await _dbContext.Users.FindAsync(id);
        }
        public async Task<User> AddNewUser(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User?> Login(User value)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(user => user.Password == value.Password && user.Gmail == value.Gmail);
        }

        public async Task<User> update(int id, User value)
        {
            _dbContext.Users.Update(value);
            await _dbContext.SaveChangesAsync();
            return value;
        }
        public void Delete(int id)
        {
        }
    }
}
