using System;

namespace Common.Entities;

public class FavouriteItems
{
    public int UserId { get; set; }
    public virtual User User { get; set; }

    public int ClothingItemId { get; set; }
    public virtual ClothingItem ClothingItem { get; set; }
}
