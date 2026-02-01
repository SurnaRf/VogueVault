using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Common.Services;

public class BaseService<T> where T : BaseEntity
{
    protected DbContext DbContext { get; set; }
    protected DbSet<T> Items { get; set; }

    public BaseService()
    {
        DbContext = new AppDbContext();
        Items = DbContext.Set<T>();
    }

    public int Count(Expression<Func<T, bool>> filter = null)
    {
        var query = Items.AsQueryable();
        if (filter != null)
        {
            query = query.Where(filter);
        }
        return query.Count();
    }
    public List<T> GetAll(
    Expression<Func<T, bool>> filter = null,
    string orderBy = null,
    bool sortAscending = false,
    int page = 1,
    int itemsPerPage = int.MaxValue)
    {
        var query = Items.AsQueryable();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        if (!string.IsNullOrEmpty(orderBy))
        {
            if (sortAscending)
            {
                query = query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            else
            {
                query = query.OrderByDescending(e => EF.Property<object>(e, orderBy));
            }
        }

        query = query
                .Skip((page - 1) * itemsPerPage)
                .Take(itemsPerPage);

        // return Items.ToList();
        //return context.Users.ToList();
        return query.ToList();
    }


    public T GetById(int id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);
        return item;
    }

    public void Save(T item)
    {
        if (item.Id > 0)
        {
            Items.Update(item); // not mandatory
        }
        else
        {
            Items.Add(item);
        }
        DbContext.SaveChanges();
    }

    public void Delete(T item)
    {
        T forDelete = Items.FirstOrDefault(x => x.Id == item.Id);
        if (forDelete == null)
            throw new Exception("Item not found");

        Items.Remove(forDelete);
        DbContext.SaveChanges();
    }
}
