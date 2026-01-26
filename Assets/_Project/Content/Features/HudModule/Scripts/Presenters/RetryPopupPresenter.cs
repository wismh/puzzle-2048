using Zenject;
using UnityEngine;

using Project.Features.GameFlowModule;

namespace Project.Features.HudModule
{
    public class RetryPopupPresenter : MonoBehaviour
    {
        [SerializeField] private RetryPopupView _view;
        
        private SignalBus _signalBus;

        [Inject]
        public void InjectDependencies(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void Awake()
        {
            _view.OnRetryClicked += OnRetry;
            
        }

        public void OnDestroy()
        {
            _view.OnRetryClicked -= OnRetry;
        }
        
        private void OnRetry()
        {
            _signalBus.Fire<RetryRequestedSignal>();
            _view.Hide();
        }
    }
}
