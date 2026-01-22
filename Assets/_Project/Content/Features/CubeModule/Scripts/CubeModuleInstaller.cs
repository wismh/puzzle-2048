using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Project.Features.CubeModule
{
    [CreateAssetMenu(menuName = "Project/CubeModule/Installer", fileName = "CubeModuleInstaller")]    
    public class CubeModuleInstaller : ScriptableObjectInstaller<CubeModuleInstaller>
    {
        [SerializeField] private List<CubeType> _baseTypes;
        [SerializeField] private int _initialPoolSize;
        [SerializeField] private CubeContext _cubePrefab;
        
        public override void InstallBindings()
        {
            Container.Bind<IColorStrategy>()
                .To<OverflowBlueColorStrategy>()
                .AsSingle();

            Container.Bind<CubeTypeFactory>()
                .AsSingle()
                .WithArguments(_baseTypes.AsReadOnly());

            Container.Bind<CubeFactory>()
                .AsSingle();

            Container
                .BindFactory<CubeContext, CubeMergeController, CubeMergeController.Factory>()
                .AsTransient();

            Container
                .BindMemoryPool<CubeContext, CubePool>()
                .WithInitialSize(_initialPoolSize)
                .FromComponentInNewPrefab(_cubePrefab);
        }
    }
}
