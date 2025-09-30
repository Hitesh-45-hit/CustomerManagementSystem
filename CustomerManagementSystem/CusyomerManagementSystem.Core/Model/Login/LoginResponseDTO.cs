using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.Core.Model.Login
{
    public class LoginResponseDTO
    {
        public string UserName { get; set; }
        public string Pwd { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int UserId { get; set; }
    }
}
