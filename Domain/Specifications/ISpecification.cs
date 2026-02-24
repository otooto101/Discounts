using System.Linq.Expressions;

public interface ISpecification<T>
{
    Expression<Func<T, bool>> Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>> OrderBy { get; }
    Expression<Func<T, object>> OrderByDescending { get; }

    // --- Pagination Properties ---
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
    bool IsNoTracking { get; }
}