using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Common.Entities;

public class Outfit : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int UserId { get; set; }
    [JsonIgnore]
    public virtual User User { get; set; }

    public virtual ICollection<OutfitItem> OutfitItems { get; set; }

    public Outfit()
    {
        OutfitItems = new List<OutfitItem>();
    }

}
