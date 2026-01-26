using Zenject;

namespace Project.Features.GameFlowModule
{
    public class GameFlowStateMachineInstaller : Installer<GameFlowStateMachineInstaller> 
    {
        public override void InstallBindings() 
        {
            Container.Bind<GameFlowStateMachine>()
                .AsSingle();

            Container.Bind<GlobalGameFlowState>()
                .AsSingle();
            
            Container.Bind<StartRoundFlowState>()
                .AsSingle();
            
            Container.Bind<ReloadRoundFlowState>()
                .AsSingle();
        }
    }
}