using System.Collections.Generic;
namespace Project.Core.ObjectRegistryModule
{
    public class ObjectRegistry<T> : IObjectRegistry<T>
    {
        protected readonly HashSet<T> _objects = new();

        public virtual void Register(T obj)
        {
            _objects.Add(obj);
        }


        public virtual void Unregister(T obj)
        {
            _objects.Remove(obj);
        }
        
        public IReadOnlyCollection<T> All => _objects;
    }
}
