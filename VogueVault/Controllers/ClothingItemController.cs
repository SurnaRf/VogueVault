using System;
using System.Linq.Expressions;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.ClothingItems;
using VogueVault.Infrastructure.ResponseDTOs.ClothingItems;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClothingItemsController
        : BaseCrudController<
            ClothingItem,
            ClothingItemService,
            ClothingItemRequest,
            ClothingItemGetRequest,
            ClothingItemGetResponse>
    {
        protected override void PopulateEntity(
            ClothingItem item,
            ClothingItemRequest model,
            out string error)
        {
            error = null;

            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId")?.Value
            );

            item.Name = model.Name;
            item.Fit = model.Fit;
            item.Color = model.Color;
            item.Material = model.Material;
            item.ImageUrl = model.ImageUrl ?? item.ImageUrl;
            item.BrandId = model.BrandId;
            item.CategoryId = model.CategoryId;
            if (item.Id == 0)
            {
                item.UserId = loggedUserId;
            }

        }

        protected override Expression<Func<ClothingItem, bool>> GetFilter(
            ClothingItemGetRequest model)
        {
            if (model.Filter == null)
                return c => true;

            return c =>
                (string.IsNullOrEmpty(model.Filter.Name) || c.Name.Contains(model.Filter.Name)) &&
                (string.IsNullOrEmpty(model.Filter.Color) || c.Color.Contains(model.Filter.Color)) &&
                (model.Filter.BrandId == null || c.BrandId == model.Filter.BrandId) &&
                (model.Filter.CategoryId == null || c.CategoryId == model.Filter.CategoryId);
        }

        protected override void PopulateGetResponse(
            ClothingItemGetRequest request,
            ClothingItemGetResponse response)
        {
            response.Filter = request.Filter;
        }
    }
}
