using System;
using System.Text.Json.Serialization;

namespace Common.Entities;

public class ClothingItem : BaseEntity
{
    public string Name { get; set; }

    public string Fit { get; set; }

    public string Color { get; set; }

    public string Material { get; set; }

    public int BrandId { get; set; }

    public int CategoryId { get; set; }

    public int UserId { get; set; }

    public string ImageUrl { get; set; }

    [JsonIgnore]
    public virtual Brand Brand { get; set; }

    [JsonIgnore]
    public virtual Category Category { get; set; }

    [JsonIgnore]
    public virtual User User { get; set; }
}
