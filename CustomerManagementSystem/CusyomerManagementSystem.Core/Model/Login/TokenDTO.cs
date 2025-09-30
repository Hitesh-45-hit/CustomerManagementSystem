using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.Core.Model.Login
{
    public class TokenDTO
    {
        public string Token { get; set; } = string.Empty;
        public LoginDTO LoginDTO { get; set; } = new LoginDTO();
    }
}
