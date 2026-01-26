using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeSpawnMediator : IInitializable, IDisposable
    {
        private readonly BoardCubeSpawner _boardCubeSpawner;
        private readonly BoardCubeController _boardCubeController;
        private readonly BoardView _boardView;
        private readonly BoardConfig _boardConfig;
        
        public BoardCubeSpawnMediator(
            BoardContext boardContext,
            BoardConfig boardConfig
            )
        {
            _boardConfig = boardConfig;
            _boardView = boardContext.BoardView;
            _boardCubeSpawner = boardContext.BoardCubeSpawner;
            _boardCubeController = boardContext.BoardCubeController;
        }
        
        public void Initialize()
        {
            _boardCubeController.OnShoot += Recharge;
        }
        
        public void Dispose()
        {
            _boardCubeController.OnShoot -= Recharge;
        }

        private void Recharge()
        {
            _ = RechargeAsync();
        }

        private async UniTask RechargeAsync()
        {
            await UniTask.Delay(_boardConfig.SpawnDelay);
            SpawnNewCube();
        }

        public void SpawnNewCube()
        {
            var cube = _boardCubeSpawner.Spawn();
            _boardView.SetCurrentCube(cube);
        }
        
        public class Factory : PlaceholderFactory<BoardContext, BoardCubeSpawnMediator> {}
    }
}
