using System;
using System.Linq.Expressions;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Category;
using VogueVault.Infrastructure.ResponseDTOs.Categories;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController
        : BaseCrudController<Category, CategoryService, CategoryRequest, CategoryGetRequest, CategoryGetResponse>
    {
        protected override void PopulateEntity(Category item, CategoryRequest model, out string error)
        {
            error = null;

            item.Name = model.Name;
            item.IsSeasonal = model.IsSeasonal;
        }

        protected override Expression<Func<Category, bool>> GetFilter(CategoryGetRequest model)
        {
            if (model.Filter == null)
                return c => true;

            return c =>
                (string.IsNullOrEmpty(model.Filter.Name) || c.Name.Contains(model.Filter.Name)) &&
                (model.Filter.IsSeasonal == null || c.IsSeasonal == model.Filter.IsSeasonal);
        }

        protected override void PopulateGetResponse(CategoryGetRequest request, CategoryGetResponse response)
        {
            response.Filter = request.Filter;
        }
    }
}
