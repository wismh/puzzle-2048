using Project.Features.CubeModule;
using Zenject;
using System;

namespace Project.Features.LevelModule
{
    public class ScoreController : IInitializable, IDisposable
    {
        private readonly PlayerData _playerData;
        private readonly SignalBus _signalBus;
        
        public ScoreController(
            PlayerData playerData,
            SignalBus signalBus
            )
        {
            _playerData = playerData;
            _signalBus = signalBus;
        }
        public void Initialize()
        {
            _signalBus.Subscribe<CubeMergeSignal>(HandleCubeMerge);
        }
        
        public void Dispose()
        {
            _signalBus.Unsubscribe<CubeMergeSignal>(HandleCubeMerge);
        }
        
        private void HandleCubeMerge(CubeMergeSignal signal)
        {
            _playerData.Score += signal.CubeType.Number / 2;
        }
    }
}
