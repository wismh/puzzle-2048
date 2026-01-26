using System;
using Zenject;
using UnityEngine;

using Project.Features.CubeModule;
using Project.Features.GameFlowModule;

namespace Project.Features.GamePlayModule
{
    public class LevelRulesController : IInitializable, IDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly DeathLineController _deathLineController;
        private readonly LevelRulesConfig _levelRulesConfig;
        
        private bool _lostWasFired = false;
        
        public LevelRulesController(SignalBus signalBus,
                                    DeathLineController deathLineController,
                                    LevelRulesConfig levelRulesConfig)
        {
            _signalBus = signalBus;
            _levelRulesConfig = levelRulesConfig;
            _deathLineController = deathLineController;
        }
        
        public void Initialize()
        {
            _deathLineController.OnDeathLine += HandleDeathLine;
            _signalBus.Subscribe<CubeMergeSignal>(OnCubeMerged);
        }

        public void Dispose()
        {
            _deathLineController.OnDeathLine -= HandleDeathLine;
            _signalBus.Unsubscribe<CubeMergeSignal>(OnCubeMerged);
        }
        
        private void OnAllGoalsCompleted()
        {
            _signalBus.Fire<LevelWonSignal>();
        }
        
        private void OnPlayerLost()
        {
            _signalBus.Fire<LevelLostSignal>();
        }
        
        private void OnCubeMerged(CubeMergeSignal signal)
        {
            if (signal.CubeType.Number == _levelRulesConfig.NumberToWin)
                OnAllGoalsCompleted();
        }
        
        private void HandleDeathLine(CubeContext cube)
        {
            if (_lostWasFired || cube.ShootTime <= 0)
                return;
            
            if (Time.time > cube.ShootTime + _levelRulesConfig.TimeAfterSpawnToCheckDeathLine)
            {
                OnPlayerLost();
                _lostWasFired = true;
            }
        }
    }
}
