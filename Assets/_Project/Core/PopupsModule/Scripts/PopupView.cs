using System;
using UnityEngine;

namespace Project.Core.PopupsModule
{
    public abstract class PopupView : MonoBehaviour, IPopup
    {
        [SerializeField] protected CanvasGroup canvasGroup;

        public virtual void Show()
        {
            gameObject.SetActive(true);
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }
        
        public virtual void Hide()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        }
    }
    
    public abstract class PopupView<TPayload>
        : PopupView, IPopup<TPayload>
    {
        public abstract void SetData(TPayload payload);
    }
    
    public abstract class PopupView<TPayload, TResult>
        : PopupView<TPayload>, IPopup<TPayload, TResult>
    {
        public event Action<TResult> Completed;

        protected void Complete(TResult result)
        {
            Completed?.Invoke(result);
            Hide();
        }
    }
}
