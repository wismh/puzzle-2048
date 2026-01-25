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
        
        private Rigidbody _rigidBody;
        
        public CubeType Type
        {
            get => _type;
            set
            {
                _type = value;
                _view.SetType(_type);
            }
        }
        
        public Rigidbody RigidBody => _rigidBody;
        public CubeView View => _view;
        
        [Inject]
        public void InjectDependencies(CubePool cubePool, CubeMergeController.Factory mergeControllerFactory)
        {
            _cubePool = cubePool;
            _cubeMergeController = mergeControllerFactory.Create(this);
        }

        private void Awake()
        {
            _rigidBody = GetComponent<Rigidbody>();
        }
        
        public void OnCollisionStay(Collision collision)
        {
            _cubeMergeController.HandleCollision(collision);
        }

        public void Destroy()
        {
            _cubePool.Despawn(this);
        }
    }
}
