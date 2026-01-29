using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.API.Extensions;

public static class LinqExtensions
{
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
    {
        return condition ? query.Where(predicate) : query;
    }

    public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition, Func<T, bool> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }

    public static IQueryable<T> OrderByIf<T, TKey>(this IQueryable<T> query, bool condition, Expression<Func<T, TKey>> keySelector, bool ascending = true)
    {
        if (!condition) return query;
        
        return ascending ? query.OrderBy(keySelector) : query.OrderByDescending(keySelector);
    }

    public static IEnumerable<T> OrderByIf<T, TKey>(this IEnumerable<T> source, bool condition, Func<T, TKey> keySelector, bool ascending = true)
    {
        if (!condition) return source;
        
        return ascending ? source.OrderBy(keySelector) : source.OrderByDescending(keySelector);
    }

    public static IQueryable<T> Paginate<T>(this IQueryable<T> query, int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;
        
        return query.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public static IEnumerable<T> Paginate<T>(this IEnumerable<T> source, int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;
        
        return source.Skip((page - 1) * pageSize).Take(pageSize);
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, int page, int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await query.Paginate(page, pageSize).ToListAsync();
        
        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };
    }

    public static IQueryable<T> Search<T>(this IQueryable<T> query, string searchTerm, params Expression<Func<T, string>>[] properties)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return query;

        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? searchExpression = null;

        foreach (var property in properties)
        {
            var containsExpression = Expression.Call(
                Expression.Call(property.Body, typeof(string).GetMethod("ToUpper", [])!),
                typeof(string).GetMethod("Contains", [typeof(string)])!,
                Expression.Constant(searchTerm.ToUpper())
            );

            searchExpression = searchExpression == null 
                ? containsExpression 
                : Expression.OrElse(searchExpression, containsExpression);
        }

        if (searchExpression != null)
        {
            var lambda = Expression.Lambda<Func<T, bool>>(searchExpression, parameter);
            query = query.Where(lambda);
        }

        return query;
    }

    public static IQueryable<T> Between<T, TKey>(this IQueryable<T> query, Expression<Func<T, TKey>> keySelector, TKey min, TKey max) where TKey : IComparable<TKey>
    {
        var parameter = keySelector.Parameters[0];
        
        var minExpression = Expression.GreaterThanOrEqual(keySelector.Body, Expression.Constant(min));
        var maxExpression = Expression.LessThanOrEqual(keySelector.Body, Expression.Constant(max));
        var betweenExpression = Expression.AndAlso(minExpression, maxExpression);
        
        var lambda = Expression.Lambda<Func<T, bool>>(betweenExpression, parameter);
        return query.Where(lambda);
    }

    public static IQueryable<T> In<T, TKey>(this IQueryable<T> query, Expression<Func<T, TKey>> keySelector, IEnumerable<TKey> values)
    {
        if (values == null || !values.Any())
            return query;

        var parameter = keySelector.Parameters[0];
        var valuesExpression = Expression.Constant(values.ToList(), typeof(IEnumerable<TKey>));
        
        var containsMethod = typeof(Enumerable).GetMethods()
            .First(m => m.Name == "Contains" && m.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(TKey));
            
        var containsExpression = Expression.Call(
            containsMethod,
            valuesExpression,
            keySelector.Body
        );
        
        var lambda = Expression.Lambda<Func<T, bool>>(containsExpression, parameter);
        return query.Where(lambda);
    }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
