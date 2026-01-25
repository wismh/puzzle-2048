using System.Collections.Generic;

namespace Project.Core.ObjectRegistryModule
{
    public interface IObjectRegistry<T>
    {
        void Register(T obj);
        void Unregister(T obj);

        IReadOnlyCollection<T> All { get; }
    }
}