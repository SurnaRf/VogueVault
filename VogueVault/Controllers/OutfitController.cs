using System;
using System.Linq;
using System.Linq.Expressions;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VogueVault.Infrastructure.RequestDTOs.Outfits;
using VogueVault.Infrastructure.ResponseDTOs.Outfits;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OutfitController
        : BaseCrudController<Outfit, OutfitService, OutfitRequest, OutfitGetRequest, OutfitGetResponse>
    {
        [FromServices]
        public ClothingItemService ClothingItemService { get; set; }


        protected override void PopulateEntity(Outfit item, OutfitRequest model, out string error)
        {
            Console.WriteLine("PopulateEntity called");

            error = null;

            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId").Value
            );

            item.Name = model.Name;
            item.Description = model.Description;
            item.UserId = loggedUserId;

            item.OutfitItems.Clear();
            foreach (var oi in model.OutfitItems)
            {
                item.OutfitItems.Add(new OutfitItem
                {
                    ClothingItemId = oi.ClothingItemId
                });
            }

        }



        protected override Expression<Func<Outfit, bool>> GetFilter(OutfitGetRequest model)
        {
            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId").Value
            );

            if (model.Filter == null)
                return o => o.UserId == loggedUserId;

            return o =>
                o.UserId == loggedUserId &&
                (string.IsNullOrEmpty(model.Filter.Name) || o.Name.Contains(model.Filter.Name));
        }

        protected override void PopulateGetResponse(OutfitGetRequest request, OutfitGetResponse response)
        {
            response.Filter = request.Filter;
        }

        [Authorize]
        [HttpPost("{outfitId}/items/{clothingItemId}")]
        public IActionResult AddItem(int outfitId, int clothingItemId)
        {

            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId").Value
            );

            var outfit = service.GetById(outfitId);
            if (outfit == null || outfit.UserId != loggedUserId)
                return Unauthorized();

            Console.WriteLine("loggedUserId = " + loggedUserId);
            Console.WriteLine("outfit.UserId = " + outfit.UserId);

            var item = ClothingItemService.GetById(clothingItemId);
            if (item == null || item.UserId != loggedUserId)
                return BadRequest("Clothing item not found");

            if (outfit.OutfitItems.Any(x => x.ClothingItemId == clothingItemId))
                return BadRequest("Item already in outfit");

            outfit.OutfitItems.Add(new OutfitItem
            {
                OutfitId = outfitId,
                ClothingItemId = clothingItemId
            });

            service.Save(outfit);

            return Ok();
        }

        [Authorize]
        [HttpDelete("{outfitId}/items/{clothingItemId}")]
        public IActionResult RemoveItem(int outfitId, int clothingItemId)
        {
            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId").Value
            );

            var outfit = service.GetById(outfitId);

            if (outfit == null || outfit.UserId != loggedUserId)
                return Unauthorized();

            var toRemove = outfit.OutfitItems
                .FirstOrDefault(x => x.ClothingItemId == clothingItemId);

            if (toRemove == null)
                return NotFound();

            outfit.OutfitItems.Remove(toRemove);
            service.Save(outfit);

            return Ok();
        }
    }
}
