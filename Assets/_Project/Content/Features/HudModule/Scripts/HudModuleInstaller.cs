using UnityEngine;
using Zenject;

using Project.Core.PopupsModule;

namespace Project.Features.HudModule
{
    public class HudModuleInstaller : MonoInstaller
    {
        [SerializeField] private HudView _hudView;
        
        [SerializeField] private WonPopupView _wonPopupView;
        [SerializeField] private LosePopupView _losePopupView;
        
        public override void InstallBindings()
        {
            PopupModuleInstaller.Install(Container);
            
            Container.Bind<HudView>()
                .FromInstance(_hudView);

            Container.BindInterfacesAndSelfTo<HudPresenter>()
                .AsSingle()
                .NonLazy();

            Container.Bind<WonPopupView>()
                .FromInstance(_wonPopupView)
                .AsSingle();
            
            Container.Bind<LosePopupView>()
                .FromInstance(_losePopupView) 
                .AsSingle();
        }        
    }
}
