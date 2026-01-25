using System;
using Zenject;

namespace Project.Core.ObjectRegistryModule
{
    public class RegistryLifecycle<T> 
    {
        private readonly IObjectRegistry<T> _registry;
        private readonly T _object;
        
        public RegistryLifecycle(IObjectRegistry<T> registry, T obj)
        {
            _registry = registry;
            _object = obj;
            
            Initialize();
        }

        ~RegistryLifecycle()
        {
            Dispose();
        }
        
        private void Initialize()
        {
            _registry.Register(_object);
        }
        
        private void Dispose()
        {
            _registry.Unregister(_object);
        }
        
        public class Factory : PlaceholderFactory<T, RegistryLifecycle<T>> {}
    }
}
