using Project.Core.AssetLoaderModule;
using Project.Core.SceneLoaderServiceModule;
using Project.Features.GameFlowModule;
using UnityEngine;
using Zenject;

namespace Project.Features.GameBootstrapModule 
{
    [CreateAssetMenu(menuName = "Configurations/GameBootstrap/" + nameof(ProjectContextInstaller),
        fileName = nameof(ProjectContextInstaller) + "_Default", order = 0)]
    public class ProjectContextInstaller : ScriptableObjectInstaller<ProjectContextInstaller>
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            SceneLoaderServiceModuleInstaller.Install(Container);
            AssetLoaderInstaller.Install(Container);
            GameFlowInstaller.Install(Container);
        }
    }
}
