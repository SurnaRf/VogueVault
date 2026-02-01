using System;
using System.Collections.Generic;

namespace Common.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public virtual ICollection<ClothingItem> ClothingItems { get; set; }

    public virtual ICollection<Outfit> Outfits { get; set; }

    public virtual ICollection<FavouriteItems> FavouriteItems { get; set; }

    public User()
    {
        ClothingItems = new List<ClothingItem>();
        Outfits = new List<Outfit>();
        FavouriteItems = new List<FavouriteItems>();
    }
}
