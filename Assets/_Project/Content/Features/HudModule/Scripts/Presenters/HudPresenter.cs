using System;
using Project.Core.PopupsModule;
using Project.Features.GameFlowModule;
using Zenject;

using Project.Features.LevelModule;

namespace Project.Features.HudModule
{
    public class HudPresenter : ITickable, IInitializable, IDisposable
    {
        private readonly HudView _view;
        private readonly SignalBus _signalBus;
        private readonly PlayerData _playerData;
        private readonly IPopupService _popupService;
        
        public HudPresenter(
            HudView view,
            PlayerData playerData,
            SignalBus signalBus,
            IPopupService popupService
            )
        {
            _popupService = popupService;
            _playerData = playerData;
            _signalBus = signalBus;
            _view = view;
        }
        
        public void Tick()
        {
            _view.ScoreView.SetScore(_playerData.Score);
        }
        
        public void Initialize()
        {
            _signalBus.Subscribe<LevelWonSignal>(OnWin);
            _signalBus.Subscribe<LevelLostSignal>(OnLose);   
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<LevelWonSignal>(OnWin);
            _signalBus.Unsubscribe<LevelLostSignal>(OnLose);   
        }
        
        private void OnLose()
        {
            _popupService.Show<LosePopupView>();
        }
        
        private void OnWin()
        {
            _popupService.Show<WonPopupView>();
        }
    }
}
