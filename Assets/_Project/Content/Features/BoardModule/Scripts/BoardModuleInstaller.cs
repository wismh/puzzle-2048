using Project.Core.AssetLoaderModule;
using Project.Generated;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardModuleInstaller : MonoInstaller
    {
        [SerializeField] private Camera _camera;
        
        public override void InstallBindings()
        {
            var addressablesAssetLoaderService = Container.Resolve<IAddressablesAssetLoaderService>();
            var boardConfig = addressablesAssetLoaderService.LoadAsset<BoardConfig>(
                Address.DefaultLocalGroup.BoardConfig_Default
            );
            
            Container.Bind<BoardConfig>()
                .FromInstance(boardConfig)
                .AsSingle();
            
            Container.Bind<Camera>()
                .FromInstance(_camera);
            
            Container
                .BindFactory<BoardContext, BoardCubeSpawnMediator, BoardCubeSpawnMediator.Factory>()
                .AsTransient();
            
            Container
                .BindFactory<BoardView, BoardCubeController, BoardCubeController.Factory>()
                .AsTransient();
            
            Container
                .BindFactory<BoardView, BoardCubeSpawner, BoardCubeSpawner.Factory>()
                .AsTransient();
        }
    }
}
