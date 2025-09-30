using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ServiceManagement.Core.Area.Login;
using ServiceManagement.Core.Model.Login;
using ServiceManagement.DataModel.Tables;
using ServiceManagement.Infrastructure.DB;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceManagement.Infrastructure.Area.Login
{
    public class LoginService : IloginInterface
    {
        private readonly AppDbContext dBContext;
        public IConfiguration configuration;

        public LoginService(AppDbContext dBContext, IConfiguration config)
        {
            this.dBContext = dBContext;
            this.configuration = config;
        }

        public TokenDTO ValidateUser(LoginDTO loginDTO)
        {
            //var user = dBContext.User.FirstOrDefault(u => u.UserName == loginDTO.Username && string.Equals(u.PassWord, loginDTO.Password, StringComparison.Ordinal));
            var user = dBContext.Users.FirstOrDefault(u => u.UserName == loginDTO.Username && string.Equals(u.PassWord, loginDTO.Password));

            if (user != null)
            {
                var userRole = dBContext.UserRoles.Where(u => u.UserId == user.Id).First();
                Role role = dBContext.Roles.Where(r => r.Id == userRole.RoleId).First();

                var empId = 0;
                var userId = 0;
                var branchId = 0;
                var roleId = 0;

                switch (role.Id)
                {
                    case 1:
                        roleId = role.Id;
                        userId = user.Id;
                        break;

                    case 7:
                        var empObject = dBContext.EmployeeDetails.Where(b => b.UserId == user.Id).First();
                        empId = empObject.UserId;
                        branchId = empObject.BranchId;
                        roleId = role.Id;
                        break;

                }
                var claims = new[] {
                        new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub, configuration["Jwt:Subject"]),
                        new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                        new Claim("UserId", userId.ToString()),
                        new Claim("Role", role.RoleName),
                        new Claim("BranchID",branchId.ToString()),
                        new Claim("RoleId",roleId.ToString()),
                        new Claim("EmpId", empId.ToString()),
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    configuration["Jwt:Issuer"],
                    configuration["Jwt:Audience"],
                    claims,
                    expires: DateTime.UtcNow.AddDays(1),
                    signingCredentials: signIn);

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                return new TokenDTO { Token = tokenString };
            }

            return new TokenDTO();
        }

        public async Task<GetUserNameDTO> GetUserName(int Id)
        {
            var userName = await dBContext.EmployeeDetails
                                    .Where(u => u.UserId == Id)
                                    .Select(x => new GetUserNameDTO
                                    {
                                        FirstName = x.FirstName,
                                        LastName = x.LastName,
                                    })
                                    .FirstOrDefaultAsync();
            GetUserNameDTO getUserNameDTO = userName;
            return getUserNameDTO;
        }

        public async Task<ChangePasswordDTO> ChangePassword(ChangePasswordDTO changePasswordDTO)
        {
            try
            {
                var user = await dBContext.Users.FindAsync(changePasswordDTO.UserId);

                if (user.PassWord != changePasswordDTO.OldPassword)
                    throw new Exception("Old Password is not correct");

                user.PassWord = changePasswordDTO.NewPassword;
                dBContext.Users.Update(user);
                await dBContext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception( e.Message);
            }
            return changePasswordDTO;
        }

        public async Task<LoginResponseDTO> SimpleLogin(LoginDTO loginDTO)
        {
            var user = dBContext.Users
                   .FirstOrDefault(u => u.UserName == loginDTO.Username && u.PassWord == loginDTO.Password);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            var UserRole = dBContext.UserRoles
                    .Include(ur => ur.Role)
                    .FirstOrDefault(ur => ur.UserId == user.Id);
            return new LoginResponseDTO
            {
                UserName = user.UserName,
                Pwd = user.PassWord,
                RoleId = UserRole.RoleId,
                RoleName = UserRole.Role?.RoleName ?? "Unknown",
                UserId = user.Id
            };
        }


    }
}


