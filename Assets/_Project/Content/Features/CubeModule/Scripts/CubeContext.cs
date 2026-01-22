using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeContext : MonoBehaviour
    {
        [SerializeField] private CubeView _view;
        
        private CubeType _type;
        private CubeMergeController _cubeMergeController;
        private CubePool _cubePool;
        
        public CubeType Type
        {
            get => _type;
            set
            {
                _type = value;
                _view.SetType(_type);
            }
        }
        
        [Inject]
        public void InjectDependencies(CubePool cubePool, CubeMergeController.Factory mergeControllerFactory)
        {
            _cubePool = cubePool;
            _cubeMergeController = mergeControllerFactory.Create(this);
        }

        public void OnCollisionEnter(Collision collision)
        {
            _cubeMergeController.OnCollisionEnter(collision);
        }

        public void Destroy()
        {
            _cubePool.Despawn(this);
        }
    }
}
