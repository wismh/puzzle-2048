using Project.Core.AssetLoaderModule;
using Project.Features.CubeModule;
using Project.Generated;
using UnityEngine;
using Zenject;

namespace Project.Features.GameFlowModule
{
    public class GameFlowInstaller : Installer<GameFlowInstaller>
    {
        public override void InstallBindings()
        {
            GameFlowStateMachineInstaller.Install(Container);
            
            Container.DeclareSignal<RetryRequestedSignal>();
            Container.DeclareSignal<LevelWonSignal>();
            Container.DeclareSignal<LevelLostSignal>();

            Container.BindInterfacesAndSelfTo<LevelFlowController>()
                .AsSingle();
            
            
        }        
    }
}
