using Project.Features.LevelModule;
using Zenject;

namespace Project.Features.HudModule
{
    public class HudPresenter : ITickable
    {
        private readonly HudView _view;
        private readonly PlayerData _playerData;
        
        public HudPresenter(
            HudView view,
            PlayerData playerData
            )
        {
            _playerData = playerData;
            _view = view;
        }
        
        public void Tick()
        {
            _view.ScoreView.SetScore(_playerData.Score);
        }
    }
}
