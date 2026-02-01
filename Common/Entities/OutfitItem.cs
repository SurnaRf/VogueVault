using System;
using System.Text.Json.Serialization;

namespace Common.Entities;

public class OutfitItem
{
    public int OutfitId { get; set; }
    [JsonIgnore]
    public virtual Outfit Outfit { get; set; }

    public int ClothingItemId { get; set; }
    public virtual ClothingItem ClothingItem { get; set; }
}
