using System;
using UnityEngine;

namespace Project.Core.ObjectRegistryModule
{
    public static class ObjectQueryUnityExtensions
    {
        public static T FindNearest<T>(
            this IObjectRegistry<T> registry,
            Vector3 from,
            Func<T, Vector3> positionSelector,
            Func<T, bool> filter = null)
        {
            T nearest = default;
            var minSqr = float.MaxValue;
            
            foreach (var obj in registry.All)
            {
                if (obj != null && filter != null && !filter(obj))
                    continue;
                
                var pos = positionSelector(obj);
                var sqr = (pos - from).sqrMagnitude;
                
                if (!(sqr < minSqr)) 
                    continue;
                
                minSqr = sqr;
                nearest = obj;
            }
            
            return nearest;
        }
    }
}
