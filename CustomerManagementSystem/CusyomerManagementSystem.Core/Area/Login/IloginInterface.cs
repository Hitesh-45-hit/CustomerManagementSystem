using ServiceManagement.Core.Model.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.Core.Area.Login
{
    public interface IloginInterface
    {
        TokenDTO ValidateUser(LoginDTO loginDTO);
        public Task<GetUserNameDTO> GetUserName(int Id);
        public Task<ChangePasswordDTO> ChangePassword(ChangePasswordDTO changePasswordDTO);
        public Task<LoginResponseDTO> SimpleLogin(LoginDTO loginDTO);
    }
}
