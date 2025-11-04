using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp.BLL.DTOs.Auth
{
    public class AuthResponse
    {
        public required string UserName { get; set; }
        public required string JwtToken { get; set; }
    }
}
