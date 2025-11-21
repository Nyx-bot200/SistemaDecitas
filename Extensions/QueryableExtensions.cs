using System.Linq.Expressions;
using System.Reflection;

namespace SistemaDecitas.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> OrderByField<T>(
          this IQueryable<T> source,
          string fieldName,
          bool ascending)
        {
            if (string.IsNullOrEmpty(fieldName))
                return source;

            var type = typeof(T);
            var property = type.GetProperty(
                fieldName,
                BindingFlags.IgnoreCase |
                BindingFlags.Public |
                BindingFlags.Instance
            );

            if (property == null)
                throw new ArgumentException($"Propiedad '{fieldName}' no encontrada en {type.Name}");

            var parameter = Expression.Parameter(type, "x");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var lambda = Expression.Lambda(propertyAccess, parameter);

            string methodName = ascending ? "OrderBy" : "OrderByDescending";

            var resultExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { type, property.PropertyType },
                source.Expression,
                Expression.Quote(lambda)
            );

            return source.Provider.CreateQuery<T>(resultExpression);
        }
    }
}
