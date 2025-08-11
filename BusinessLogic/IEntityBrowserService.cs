using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public interface IEntityBrowserService
    {
        Type? ResolveEntityType (string simpleName);
        IReadOnlyList<PropertyInfo> GetFilterableProperties(Type entityType);
        IReadOnlyList<PropertyInfo> GetOrderedGridProperties (Type entityType);
        IEnumerable<object> GetAll (Type entityType);
        IEnumerable<object> ApplyeFileter (Type entityType, IEnumerable<object> source, IDictionary<string, string> filters);
    }
}
