using System;
using Zenject;

namespace Project.Features.GameFlowModule
{
    public class LevelFlowController : IInitializable, IDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly GameFlowStateMachine _gameFlowStateMachine;

        public LevelFlowController(SignalBus signalBus,
                                   GameFlowStateMachine gameFlowStateMachine)
        {
            _gameFlowStateMachine = gameFlowStateMachine;
            _signalBus = signalBus;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<RetryRequestedSignal>(OnRetryRequested);
        }
        
        public void Dispose()
        {
            _signalBus.Unsubscribe<RetryRequestedSignal>(OnRetryRequested);
        }
        
        private void OnRetryRequested()
        {
            ReloadRound();
        }
        
        private void ReloadRound()
        {
            _gameFlowStateMachine.Enter<ReloadRoundFlowState>();
        }
    }
}
