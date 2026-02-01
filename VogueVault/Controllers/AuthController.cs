using System;
using System.Collections.Generic;
using System.Linq;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Auth;
using VogueVault.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService userService;
        private readonly PasswordService passwordService;
        private readonly TokenService tokenService;

        public AuthController(UserService userService, PasswordService passwordService, TokenService tokenService)
        {
            this.userService = userService;
            this.passwordService = passwordService;
            this.tokenService = tokenService;
        }

        [HttpPost]
        public IActionResult CreateToken([FromBody] AuthTokenRequest model)
        {
            Console.WriteLine(">>> CreateToken reached");
            Console.WriteLine($"Model null? {model == null}");
            Console.WriteLine($"Username from model: {model.Username}");
            Console.WriteLine($"Password from model: {model.Password}");

            /*  if (!ModelState.IsValid)
             {
                 return BadRequest(
                     ServiceResultExtentions<List<Error>>.Failure(null, ModelState)
                 );
             } */

            var users = userService.GetAll();
            Console.WriteLine($"Users count from service: {users.Count}");
            var user = users.FirstOrDefault(u => u.Username == model.Username);
            Console.WriteLine($"User found? {user != null}");
            if (user != null)
            {
                Console.WriteLine($"User.Username: {user.Username}");
                Console.WriteLine($"User.PasswordHash: {user.PasswordHash}");
            }

            if (user == null)
            {
                ModelState.AddModelError("Global", "Invalid username or password.");
                return Unauthorized(
                    ServiceResultExtentions<List<Error>>.Failure(null, ModelState)
                );
            }

            bool isPasswordValid = passwordService.VerifyPassword(user, user.PasswordHash, model.Password);
            Console.WriteLine($"isPasswordValid: {isPasswordValid}");

            if (!isPasswordValid)
            {
                ModelState.AddModelError("Global", "Invalid username or password.");
                return Unauthorized(
                    ServiceResultExtentions<List<Error>>.Failure(null, ModelState)
                );
            }

            ModelState.Clear();


            string token = tokenService.CreateToken(user);

            Console.WriteLine("ModelState errors before return:");
            foreach (var kv in ModelState)
            {
                foreach (var err in kv.Value.Errors)
                {
                    Console.WriteLine($"MODEL ERROR: {kv.Key} -> {err.ErrorMessage}");
                }
            }


            return Ok(new { token });
        }

    }
}
