using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Back_U2_W3_D5_Evento.Services
{
    public sealed class AuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<ApplicationUser?> AuthenticateUserAsync(string email, string password)
        {

            ApplicationUser? user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return null;
            }

            var signedIn = await _signInManager.CheckPasswordSignInAsync(user, password, false);

            if (!signedIn.Succeeded)
            {
                return null;
            }

            return user;
        }

        public async Task<string> BuildTokenAsync(ApplicationUser authenticatedUser)
        {
            var secretKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("d9061e260f978ac457cfb06f7bb5653a679611650148426d199642326fad7204"));

            var creds = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(120);

            var userRoles = await _userManager.GetRolesAsync(authenticatedUser);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, authenticatedUser.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, authenticatedUser.UserName),
            };

            for (int i = 0; i < userRoles.Count; i++)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRoles[i]));
            }

            var token = new JwtSecurityToken(
                issuer: "server.com",
                audience: "client.com",
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
