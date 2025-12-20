using Back_U2_W3_D5_Evento.Helpers;
using Back_U2_W3_D5_Evento.Model.Entity;
using Back_U2_W3_D5_Evento.Model.Entity.Requests;
using Back_U2_W3_D5_Evento.Services;
using Back_U2_W3_D5_Evento.Model.Entity.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Back_U2_W3_D5_Evento.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AuthService _authService;
        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, AuthService authService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authService = authService;
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest registerRequest)
        {
            ApplicationUser user = new ApplicationUser()
            {
                Email = registerRequest.Email,
                FirstName = registerRequest.FirsName,
                LastName = registerRequest.LastName,
                UserName = registerRequest.UserName,
                CreatedAt = DateTime.Now,
                Active=true
            };

            IdentityResult userCreated = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!userCreated.Succeeded)
            {
                RegisterResponse response = new RegisterResponse()
                {
                    Success = false,
                    Errors = userCreated.Errors,
                    Message = "Errore durante la creazione dell'utente"
                };

                return BadRequest(response);
            }

            IdentityResult roleAssigned = await _userManager.AddToRoleAsync(user, StringConstants.UserRole);

            if (!roleAssigned.Succeeded)
            {

                RegisterResponse response = new RegisterResponse()
                {
                    Success = false,
                    Errors = roleAssigned.Errors,
                    Message = "Errore durante l'assegnamento al ruolo"
                };

                await _userManager.DeleteAsync(user);

                return BadRequest(response);
            }

            return Created();
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest loginRequest)
        {
            ApplicationUser? authenticatedUser = await _authService.AuthenticateUserAsync(loginRequest.Email, loginRequest.Password);

            if (authenticatedUser == null)
            {
                return Unauthorized();
            }

            var tokenString = await _authService.BuildTokenAsync(authenticatedUser);

            return Ok(new LoginResponse
            {
                Success = true,
                Token = tokenString
            });
        }
    }
}