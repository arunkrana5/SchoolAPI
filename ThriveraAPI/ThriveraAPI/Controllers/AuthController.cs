using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ThriveraAPI.Interface;
using ThriveraAPI.Models;

namespace ThriveraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthHelper _auth;
        public AuthController(IConfiguration configuration, IAuthHelper auth)
        {
            _configuration = configuration;
            _auth = auth;
        }
        [HttpPost("login")]
        public IActionResult Login(User.Login model)
        {
            User.Details Model = new User.Details();
            Model = _auth.GetLogin(model);
            if (Model.status)
            {
                return Ok(new { token = GenerateJwtToken(Model) });
            }
            return Unauthorized();
        }
        private string GenerateJwtToken(User.Details user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtKey"]));
            var cred = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var claims = new Claim[]
            {
                new Claim("LoginID", user.LoginID.ToString()),
                new Claim("UserID", user.UserID.ToString()),
                new Claim("RoleID", user.RoleID.ToString()),
                new Claim("RoleName", user.RoleName.ToString()),
                new Claim("EMPID", user.EMPID.ToString()),
                new Claim("EMPName", user.EMPName.ToString()),
                new Claim("EMPCode", user.EMPCode.ToString()),
                new Claim("Phone", user.Phone.ToString()),
                new Claim("Email", user.Email.ToString()),
                new Claim("Gender", user.Gender.ToString()),
                new Claim("DesignName", user.DesignName.ToString()),
                new Claim("DeptName", user.DeptName.ToString()),
                new Claim("AttendenceStatus", user.AttendenceStatus.ToString()),
                new Claim("DealerID", user.DealerID.ToString()),
                new Claim("DealerCode", user.DealerCode.ToString()),
                new Claim("DealerName", user.DealerName.ToString()),
                new Claim("ImageURL", user.ImageURL.ToString()),
                new Claim("CompanyCode", user.CompanyCode.ToString()),
                new Claim("ConfigToken", user.ConfigToken.ToString()),
                new Claim("DealerArea", user.DealerArea.ToString())
            };
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtIssuer"],
                audience: _configuration["JwtAudience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials:cred
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
