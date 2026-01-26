using System;
using UnityEngine;

using Project.Core.ObjectRegistryModule;
using Project.Features.CubeModule;
using Zenject;

namespace Project.Features.GamePlayModule 
{
    public class DeathLineController : MonoBehaviour
    {
        [SerializeField] private Transform _deathLine;
        
        public event Action<CubeContext> OnDeathLine;
        
        private IObjectRegistry<CubeContext> _cubesRegistry;
        
        [Inject]
        public void InjectDependencies(IObjectRegistry<CubeContext> cubesRegistry) 
        {
            _cubesRegistry = cubesRegistry;
        }

        private void Update()
        {
            foreach (var cube in _cubesRegistry.All)
                if (cube.transform.position.z < _deathLine.position.z)
                    OnDeathLine?.Invoke(cube);
        }
    }
}