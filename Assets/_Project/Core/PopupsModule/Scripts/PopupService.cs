using Zenject;

namespace Project.Core.PopupsModule
{
    public class PopupService : IPopupService
    {
        private readonly DiContainer _container;
        
        public PopupService(DiContainer container)
        {
            _container = container;
        }
        
        public void Show<TPopup>() where TPopup : IPopup
        {
            var popup = _container.Resolve<TPopup>();
            popup.Show();
        }
        
        public void Show<TPopup, TPayload>(TPayload payload)
            where TPopup : IPopup<TPayload>
        {
            var popup = _container.Resolve<TPopup>();
            popup.SetData(payload);
            popup.Show();
        }
    }
}
