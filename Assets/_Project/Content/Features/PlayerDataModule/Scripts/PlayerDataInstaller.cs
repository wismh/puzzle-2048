using UnityEngine;
using Zenject;

namespace Project.Features.LevelModule
{
    [CreateAssetMenu(menuName = "Project/PlayerData/Installer", fileName = "PlayerDataInstaller")]
    public class PlayerDataInstaller : ScriptableObjectInstaller<PlayerDataInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<PlayerData>()
                .AsSingle();
            
            Container.BindInterfacesAndSelfTo<ScoreController>()
                .AsSingle()
                .NonLazy();
        }
    }
}
