using DatingApp.BLL.Interfaces;
using DatingApp.DAL.Entities;
using DatingApp.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp.BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;

        public AccountService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> UserExists(string username)
        {
            return await _userRepository.UserExistsAsync(username);
        }

        public async Task Register(User user)
        {
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _userRepository.GetByUsernameAsync(username);
        }
    }
}
