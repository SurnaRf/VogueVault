using System;
using System.Collections.Generic;

namespace Common.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; }

    public string Country { get; set; }

    public int EstablishedYear { get; set; }

    public Boolean IsLuxury { get; set; }

    public virtual List<ClothingItem> ClothingItems { get; set; }
}
