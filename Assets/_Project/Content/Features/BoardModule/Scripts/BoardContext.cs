using System;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardContext : MonoBehaviour
    {
        [SerializeField] private BoardView _boardView;   
        
        private BoardCubeSpawner _boardCubeSpawner;
        private BoardCubeController _boardCubeController;
        private BoardCubeSpawnMediator _boardCubeSpawnMediator;
        
        public BoardCubeSpawner BoardCubeSpawner => _boardCubeSpawner;
        public BoardCubeController BoardCubeController => _boardCubeController;
        public BoardCubeSpawnMediator BoardCubeSpawnMediator => _boardCubeSpawnMediator;
        public BoardView BoardView => _boardView;

        [Inject]
        public void InjectDependencies(
            BoardCubeSpawner.Factory boardCubeSpawnerFactory,
            BoardCubeController.Factory boardCubeControllerFactory,
            BoardCubeSpawnMediator.Factory boardCubeSpawnMediatorFactory
            )
        {
            _boardCubeSpawner = boardCubeSpawnerFactory.Create(_boardView);
            _boardCubeController = boardCubeControllerFactory.Create(_boardView);
            _boardCubeSpawnMediator = boardCubeSpawnMediatorFactory.Create(this);
        }

        private void Start()
        {
            _boardCubeController.Initialize();
            _boardCubeSpawnMediator.Initialize();
        }

        private void OnDestroy()
        {
            _boardCubeController.Dispose();   
            _boardCubeSpawnMediator.Dispose();
        }
    }
}
