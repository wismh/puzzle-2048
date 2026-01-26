using Project.Core.AssetLoaderModule;
using Project.Generated;
using UnityEngine;
using Zenject;

namespace Project.Features.GamePlayModule
{
    public class GamePlayInstaller : MonoInstaller
    {
        [SerializeField] private DeathLineController _deathLine;
        
        public override void InstallBindings()
        {
            var addressablesAssetLoaderService = Container.Resolve<IAddressablesAssetLoaderService>();
            var levelRulesConfig = addressablesAssetLoaderService.LoadAsset<LevelRulesConfig>(
                Address.DefaultLocalGroup.LevelRulesConfig
            );
            
            Container.Bind<LevelRulesConfig>()
                .FromInstance(levelRulesConfig)
                .AsSingle();
            
            Container.Bind<DeathLineController>()
                .FromInstance(_deathLine)
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<LevelRulesController>()
                .AsSingle();
        }
    }
}
