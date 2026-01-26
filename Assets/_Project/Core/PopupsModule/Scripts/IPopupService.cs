namespace Project.Core.PopupsModule
{
    public interface IPopupService
    {
        void Show<TPopup>() where TPopup : IPopup;
        void Show<TPopup, TPayload>(TPayload payload) where TPopup : IPopup<TPayload>;
    }
}
