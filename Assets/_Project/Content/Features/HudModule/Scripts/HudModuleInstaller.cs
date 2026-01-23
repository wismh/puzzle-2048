using UnityEngine;
using Zenject;

namespace Project.Features.HudModule
{
    public class HudModuleInstaller : MonoInstaller
    {
        [SerializeField] private HudView _hudView;
        
        public override void InstallBindings()
        {
            Container.Bind<HudView>()
                .FromInstance(_hudView);

            Container.BindInterfacesAndSelfTo<HudPresenter>()
                .AsSingle()
                .NonLazy();
        }        
    }
}
