using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp.BLL.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(16, MinimumLength = 3)]
        public string Password { get; set; } = string.Empty;
    }
}
