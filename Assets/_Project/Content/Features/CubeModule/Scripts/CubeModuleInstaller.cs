using System.Collections.Generic;
using Project.Core.AssetLoaderModule;
using Project.Core.ObjectRegistryModule;
using Project.Generated;
using UnityEngine;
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
            Container.DeclareSignal<CubeMergeSignal>();
            
            var addressablesAssetLoaderService = Container.Resolve<IAddressablesAssetLoaderService>();
            var cubeConfig = addressablesAssetLoaderService.LoadAsset<CubeConfig>(
                Address.DefaultLocalGroup.CubeConfig
            );

            Container.Bind<IObjectRegistry<CubeContext>>()
                .To<ObjectRegistry<CubeContext>>()
                .AsSingle();
            
            Container.BindFactory<CubeContext, RegistryLifecycle<CubeContext>, RegistryLifecycle<CubeContext>.Factory>()
                .AsTransient();

            Container.Bind<CubeConfig>()
                .FromInstance(cubeConfig)
                .AsSingle();
            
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
