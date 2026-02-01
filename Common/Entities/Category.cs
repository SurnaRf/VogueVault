using System;

namespace Common.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; }

    public bool IsSeasonal { get; set; }
}
