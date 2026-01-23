using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeSpawnMediator
    {
        private readonly BoardCubeSpawner _boardCubeSpawner;
        private readonly BoardCubeController _boardCubeController;
        private readonly BoardView _boardView;
        
        public BoardCubeSpawnMediator(
            BoardContext boardContext
            )
        {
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
            _boardCubeController.OnShoot += SpawnNewCube;
        }
        
        private void Dispose()
        {
            _boardCubeController.OnShoot -= SpawnNewCube;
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
