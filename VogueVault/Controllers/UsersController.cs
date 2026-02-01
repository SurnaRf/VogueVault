using System;
using System.Linq.Expressions;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Users;
using VogueVault.Infrastructure.ResponseDTOs.Users;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseCrudController<User, UserService, UserRequest, UserGetRequest, UsersGetResponse>
    {
        protected override void PopulateEntity(User item, UserRequest model, out string error)
        {
            error = null;

            item.Username = model.Username;
            item.FirstName = model.FirstName;
            item.LastName = model.LastName;
            item.Email = model.Email;

            if (!string.IsNullOrEmpty(model.Password))
            {
                PasswordService passwordService = new PasswordService();
                item.PasswordHash = passwordService.HashPassword(item, model.Password);
            }
        }

        protected override Expression<Func<User, bool>> GetFilter(UserGetRequest model)
        {
            return
                u =>
                    (string.IsNullOrEmpty(model.Filter.Username) || u.Username.Contains(model.Filter.Username)) &&
                    (string.IsNullOrEmpty(model.Filter.FirstName) || u.FirstName.Contains(model.Filter.FirstName)) &&
                    (string.IsNullOrEmpty(model.Filter.LastName) || u.LastName.Contains(model.Filter.LastName));
        }

        protected override void PopulateGetResponse(UserGetRequest request, UsersGetResponse response)
        {
            response.Filter = request.Filter;
        }
    }
}
