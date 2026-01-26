using Zenject;

namespace Project.Core.PopupsModule
{
    public class PopupModuleInstaller : Installer<PopupModuleInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IPopupService>()
                .To<PopupService>()
                .AsSingle();
        }
    }
}
