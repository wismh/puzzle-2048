using Project.Features.BoardModule;
using UnityEngine;

namespace Project.Features.GameBootstrapModule
{
    public class RoundSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private BoardContext _board;

        private void Start()
        {
            _board.BoardCubeSpawnMediator.SpawnNewCube();   
        }
    }
}
