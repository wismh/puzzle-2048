using System;

namespace Project.Core.PopupsModule
{
    public interface IPopup
    {
        void Show();
        void Hide();
    }
    
    public interface IPopup<in TPayload> : IPopup
    {
        void SetData(TPayload payload);
    }
    
    public interface IPopup<in TPayload, out TResult> : IPopup<TPayload>
    {
        event Action<TResult> Completed;
    }
}