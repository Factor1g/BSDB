using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class EntityBrowserService : IEntityBrowserService
    {
        private readonly IDataServiceFactory _factory;
        private static readonly string[] ColumnPriority = { "Id", "Megnevezes","Tipus", "AnyagHuf", "DijHuf" };
        private static readonly HashSet<string> ExcludedFilterProps = new(StringComparer.OrdinalIgnoreCase)
        {
            "AnyagHuf",
            "DijHuf",
            "AnyagEur"
        };
        public Type? ResolveEntityType(string simpleName)
        {
            var markerAssembly = Assembly.GetAssembly(typeof(Model.IEntity));
            
            return markerAssembly.GetTypes()
                .FirstOrDefault(t => t.Name.Equals(simpleName, StringComparison.OrdinalIgnoreCase));

        }

        public IReadOnlyList<PropertyInfo> GetFilterableProperties(Type entityType)
        {
            return entityType.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(p => (p.PropertyType == typeof(string) || p.PropertyType.IsValueType) &&
            !ExcludedFilterProps.Contains(p.Name))
                .OrderBy(p =>
                {
                    var idx = Array.IndexOf(ColumnPriority, p.Name);
                    return idx >= 0 ? idx : int.MaxValue;
                })
                .ThenBy(p => p.Name)
                .ToList();
        }

        public EntityBrowserService(IDataServiceFactory factory)
        {
            _factory = factory;
        }

        public IEnumerable<object> ApplyFilters(Type entityType, IEnumerable<object> source, IDictionary<string, string> filters)
        {
            if (source == null) return Enumerable.Empty<object>();
            if (filters == null || filters.Count == 0) return source;

            var props = entityType.GetProperties(BindingFlags.Instance | BindingFlags.Public).ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

            return source.Where(item =>
            {
                foreach (var kv in filters)
                {
                    var filterText = kv.Value;
                    if (string.IsNullOrEmpty(filterText)) continue;

                    if (!props.TryGetValue(kv.Key, out var prop)) return false;

                    var value = prop.GetValue(item)?.ToString() ?? string.Empty;
                    if (value.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) < 0) return false;
                }
                return true;
            });
        }

        public IEnumerable<object> GetAll(Type entityType)
        {
            var service = _factory.GetServiceForType(entityType);
            if (service == null) return Enumerable.Empty<object>();

            var getAll = service.GetType().GetMethod("GetAll");
            var result = getAll?.Invoke(service, null) as System.Collections.IEnumerable;

            return result.Cast<object>();
        }        

        public IReadOnlyList<PropertyInfo> GetOrderedGridProperties(Type entityType)
        {
            return entityType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .OrderBy(p =>
                {
                    var idx = Array.IndexOf(ColumnPriority, p.Name);
                    return idx >= 0 ? idx : int.MaxValue;
                }).ThenBy(p => p.Name).ToList();
        }

        
    }
}
