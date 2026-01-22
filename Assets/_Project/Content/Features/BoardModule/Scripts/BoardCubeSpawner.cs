using Project.Features.CubeModule;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeSpawner
    {
        private readonly Transform _spawnPoint;
        private readonly CubeFactory _cubeFactory;

        public BoardCubeSpawner(
             BoardView boardView,
             CubeFactory cubeFactory)
        {
            _spawnPoint = boardView.StartPoint;
            _cubeFactory = cubeFactory;
        }

        public CubeContext Spawn()
        {
            var cube = _cubeFactory.Create();
            cube.transform.position = _spawnPoint.position;
            cube.transform.SetParent(_spawnPoint);
            return cube;
        }
        
        public class Factory : PlaceholderFactory<BoardView, BoardCubeSpawner> {}
    }
}
