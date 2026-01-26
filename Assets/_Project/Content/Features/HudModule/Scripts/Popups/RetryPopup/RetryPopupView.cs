using System;
using UnityEngine;
using UnityEngine.UI;

using Project.Core.PopupsModule;

namespace Project.Features.HudModule
{
    public class RetryPopupView : PopupView
    {
        [SerializeField] private Button _retryButton;
        
        public event Action OnRetryClicked;
        
        private void Awake()
        {
            _retryButton.onClick.AddListener(() => OnRetryClicked?.Invoke());
        }
    }
}
