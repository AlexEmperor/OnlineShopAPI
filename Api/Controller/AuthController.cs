using Microsoft.AspNetCore.Mvc;
using Api.Data;
using Microsoft.AspNetCore.Identity;
using Api.Model;
using Api.ModelDto;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Api.Common;
using Api.Service;

namespace Api.Controller
{
    public class AuthController : StoreController
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly JwtTokenGenerator jwtTokenGenerator;

        public AuthController(AppDbContext DbContext,
         UserManager<AppUser> userManager,
         RoleManager<IdentityRole> roleManager, JwtTokenGenerator jwtTokenGenerator) 
        : base(DbContext)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.jwtTokenGenerator = jwtTokenGenerator;
        }

        [HttpPost]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto registerRequestDto)
        {
            if (registerRequestDto == null)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    ErrorMessages = {"Некорректная модель запроса"}
                });
            }

            var userFromDb = await DbContext.AppUsers
            .FirstOrDefaultAsync(u => u.UserName.ToLower() == registerRequestDto.UserName.ToLower());

            if (userFromDb != null)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    ErrorMessages = {"Такой пользователь есть"}
                });
            }

            var newAppUser = new AppUser
            {
                UserName = registerRequestDto.UserName,
                Email = registerRequestDto.Email,
                NormalizedEmail = registerRequestDto.Email.ToUpper(),
                FirstName = registerRequestDto.UserName
            };

            var result = await userManager.CreateAsync(
                newAppUser, registerRequestDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    ErrorMessages = {"Ошибка регистрации"}
                });
            }    

            var newRoleAppUser = registerRequestDto.Role.Equals(
                SharedData.Roles.Admin, StringComparison.OrdinalIgnoreCase)
                ? SharedData.Roles.Admin
                : SharedData.Roles.Consumer;

            await userManager.AddToRoleAsync(newAppUser, newRoleAppUser);
            
            return Ok(new ResponseServer
                {
                    StatusCode = HttpStatusCode.OK,
                    Result = "Регистрация завершена"
                });    
        }

        [HttpPost]
        public async Task<ActionResult<ResponseServer>> Login(
            [FromBody] LoginRequestDto loginRequestDto)
        {
            var userFromDb = await DbContext.AppUsers
            .FirstOrDefaultAsync(u => u.Email.ToLower() == 
            loginRequestDto.Email.ToLower());

            if (userFromDb == null 
            || !await userManager.CheckPasswordAsync(userFromDb, loginRequestDto.Password))
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    ErrorMessages = {"Такого пользователя нет"}
                });
            }

            var roles = await userManager.GetRolesAsync(userFromDb);
            var token = jwtTokenGenerator.GenerateJwtToken(userFromDb, roles);

            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = new LoginResponseDto
                {
                    Email= userFromDb.Email,
                    Token = token,
                }
            });
        }
    }
}