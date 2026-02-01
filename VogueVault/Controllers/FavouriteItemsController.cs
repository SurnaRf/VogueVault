using System;
using System.Linq;
using Common.Entities;
using Common.Services;
using Microsoft.AspNetCore.Mvc;

namespace VogueVault.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavouritesController : ControllerBase
    {
        private readonly UserService userService;
        private readonly ClothingItemService clothingItemService;

        public FavouritesController(
            UserService userService,
            ClothingItemService clothingItemService)
        {
            this.userService = userService;
            this.clothingItemService = clothingItemService;
        }

        [HttpPost("{clothingItemId}")]
        public IActionResult AddToFavourites(int clothingItemId)
        {
            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId")?.Value
            );

            var user = this.userService.GetById(loggedUserId);
            if (user == null)
                return NotFound("User not found");

            var item = this.clothingItemService.GetById(clothingItemId);
            if (item == null)
                return NotFound("Clothing item not found");

            if (user.FavouriteItems.Any(f => f.ClothingItemId == clothingItemId))
                return BadRequest("Item already in favourites");

            user.FavouriteItems.Add(new FavouriteItems
            {
                UserId = loggedUserId,
                ClothingItemId = clothingItemId
            });

            this.userService.Save(user);

            return Ok();
        }

        [HttpDelete("{clothingItemId}")]
        public IActionResult RemoveFromFavourites(int clothingItemId)
        {
            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId")?.Value
            );

            var user = this.userService.GetById(loggedUserId);
            if (user == null)
                return NotFound("User not found");

            var favourite = user.FavouriteItems
                                .FirstOrDefault(f => f.ClothingItemId == clothingItemId);

            if (favourite == null)
                return NotFound("Item not in favourites");

            user.FavouriteItems.Remove(favourite);
            this.userService.Save(user);

            return Ok();
        }

        [HttpGet]
        public IActionResult GetMyFavourites()
        {
            int loggedUserId = Convert.ToInt32(
                User.FindFirst("loggedUserId")?.Value
            );

            var user = this.userService.GetById(loggedUserId);

            return Ok(user.FavouriteItems.Select(f => f.ClothingItem));
        }
    }
}
