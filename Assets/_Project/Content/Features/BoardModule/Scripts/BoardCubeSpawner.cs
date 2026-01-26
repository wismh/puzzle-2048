using Project.Features.CubeModule;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeSpawner
    {
        private readonly Transform _spawnPoint;
        private readonly CubeFactory _cubeFactory;
        private readonly CubeTypeFactory _cubeTypeFactory;

        public BoardCubeSpawner(
             BoardView boardView,
             CubeFactory cubeFactory,
             CubeTypeFactory cubeTypeFactory
             )
        {
            _spawnPoint = boardView.StartPoint;
            _cubeTypeFactory = cubeTypeFactory;
            _cubeFactory = cubeFactory;
        }

        public CubeContext Spawn()
        {
            var cube = _cubeFactory.Create();
            cube.transform.position = _spawnPoint.position;
            cube.transform.SetParent(_spawnPoint);
            cube.Type = _cubeTypeFactory.Get(RandomCubeNumber());
            
            return cube;
        }

        private int RandomCubeNumber()
        {
            return Random.Range(1, 3) * 2;
        }
        
        public class Factory : PlaceholderFactory<BoardView, BoardCubeSpawner> {}
    }
}
