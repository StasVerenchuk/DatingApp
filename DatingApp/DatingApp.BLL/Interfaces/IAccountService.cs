using DatingApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp.BLL.Interfaces
{
    public interface IAccountService
    {
        Task<bool> UserExists(string username);
        Task Register(User user);
        Task<User?> GetUserByUsername(string username);
    }
}
