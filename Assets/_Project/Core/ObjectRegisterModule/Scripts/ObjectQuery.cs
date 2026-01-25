using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.Core.ObjectRegistryModule
{
    public class ObjectQuery<T> : IObjectQuery<T>
    {
        private readonly IObjectRegistry<T> _registry;
        
        public ObjectQuery(IObjectRegistry<T> registry)
        {
            _registry = registry;
        }
        
        public T Find(Func<T, bool> predicate)
        {
            foreach (var obj in _registry.All)
            {
                if (predicate(obj))
                    return obj;
            }
            
            return default(T);
        }

        public IEnumerable<T> FindAll(Func<T, bool> predicate)
        {
            return _registry.All.Where(predicate);
        }
    }
}
