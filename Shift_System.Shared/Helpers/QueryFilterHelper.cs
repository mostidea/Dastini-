using System.Linq.Expressions;

namespace Shift_System.Shared.Helpers
{
    public static class QueryFilterHelper
    {
        public static IQueryable<T> ApplyFilter<T>(IQueryable<T> query, FilterGroup filterGroup)
        {
            if (filterGroup == null || !filterGroup.Filters.Any())
                return query;

            var parameter = Expression.Parameter(typeof(T), "e");
            var expression = BuildExpression<T>(filterGroup, parameter);

            if (expression != null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(expression, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        private static Expression? BuildExpression<T>(FilterGroup filterGroup, ParameterExpression parameter)
        {
            Expression? combinedExpression = null;

            foreach (var simpleFilter in filterGroup.Filters)
            {
                // field değeri boşsa veya null ise anlamlı bir hata fırlat
                if (string.IsNullOrWhiteSpace(simpleFilter.Field))
                {
                    throw new ArgumentException($"Field cannot be null or empty in filter: {simpleFilter}");
                }

                // Özelliğin modelde olup olmadığını kontrol edin
                var propertyInfo = typeof(T).GetProperty(simpleFilter.Field);
                if (propertyInfo == null)
                {
                    throw new ArgumentException($"Field '{simpleFilter.Field}' is not defined for type '{typeof(T).Name}'");
                }

                var property = Expression.Property(parameter, simpleFilter.Field);
                object value = ConvertValue(simpleFilter.Value, property.Type);
                var constant = Expression.Constant(value, Nullable.GetUnderlyingType(property.Type) ?? property.Type);

                Expression comparison;

                switch (simpleFilter.Operator.ToLower())
                {
                    case "eq":
                        comparison = BuildEqualityExpression(property, constant);
                        break;

                    case "contains":
                        if (property.Type == typeof(string))
                        {
                            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                            comparison = Expression.Call(property, containsMethod!, constant);
                        }
                        else
                        {
                            throw new NotSupportedException($"'Contains' operator is only supported for string type.");
                        }
                        break;

                    case "gt":
                        comparison = Expression.GreaterThan(property, constant);
                        break;

                    case "lt":
                        comparison = Expression.LessThan(property, constant);
                        break;

                    default:
                        throw new NotSupportedException($"Operator '{simpleFilter.Operator}' is not supported.");
                }

                combinedExpression = CombineExpressions(combinedExpression, comparison, filterGroup.Logic);
            }

            return combinedExpression;
        }

        private static Expression CombineExpressions(Expression? left, Expression? right, string logic)
        {
            if (left == null) return right!;
            if (right == null) return left;

            return logic.ToLower() == "or"
                ? Expression.OrElse(left, right)
                : Expression.AndAlso(left, right);
        }

        private static Expression BuildEqualityExpression(MemberExpression property, ConstantExpression constant)
        {
            if (Nullable.GetUnderlyingType(property.Type) != null)
            {
                var hasValueExpression = Expression.Property(property, "HasValue");
                var valueExpression = Expression.Property(property, "Value");
                var equalExpression = Expression.Equal(valueExpression, constant);

                return Expression.AndAlso(hasValueExpression, equalExpression);
            }
            else
            {
                return Expression.Equal(property, constant);
            }
        }

        private static object ConvertValue(object value, Type targetType)
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Value cannot be null.");

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (value.GetType() == underlyingType)
                return value;

            try
            {
                if (underlyingType == typeof(string))
                    return value.ToString() ?? throw new InvalidOperationException("Value cannot be null or empty.");

                if (underlyingType == typeof(bool))
                    return bool.Parse(value.ToString() ?? throw new InvalidOperationException());

                if (underlyingType == typeof(DateTime))
                    return DateTime.Parse(value.ToString() ?? throw new InvalidOperationException());

                if (underlyingType == typeof(Guid))
                    return Guid.Parse(value.ToString() ?? throw new InvalidOperationException());

                if (underlyingType.IsEnum)
                    return Enum.Parse(underlyingType, value.ToString() ?? throw new InvalidOperationException());

                return Convert.ChangeType(value, underlyingType);
            }
            catch (Exception ex)
            {
                throw new InvalidCastException($"Failed to convert '{value}' to type '{targetType.Name}'.", ex);
            }
        }
    }
}
