using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeSpawnMediator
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

            Initialize();
        }

        ~BoardCubeSpawnMediator()
        {
            Dispose();
        }
        
        private void Initialize()
        {
            _boardCubeController.OnShoot += Recharge;
        }
        
        private void Dispose()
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
            var rd = cube.GetComponent<Rigidbody>();
            _boardView.SetCurrentCube(rd);
        }
        
        public class Factory : PlaceholderFactory<BoardContext, BoardCubeSpawnMediator> {}
    }
}
