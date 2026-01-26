using System;
using System.Collections.Generic;

namespace Project.Core.ObjectRegistryModule
{
    public interface IObjectQuery<out T>
    {
        T Find(Func<T, bool> predicate);
        IEnumerable<T> FindAll(Func<T, bool> predicate);
    }
}
