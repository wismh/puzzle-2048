using Project.Core.ObjectRegistryModule;
using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeContext : MonoBehaviour
    {
        [SerializeField] private CubeView _view;
        
        private CubeMergeController _cubeMergeController;
        private RegistryLifecycle<CubeContext> _registry;
        private Rigidbody _rigidBody;
        private CubePool _cubePool;
        private CubeType _type;
        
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
        
        public float LastMergeTime { get; set; }
        public float ShootTime { get; set; }
        
        [Inject]
        public void InjectDependencies(CubePool cubePool,
                                       CubeMergeController.Factory mergeControllerFactory,
                                       RegistryLifecycle<CubeContext>.Factory registryFactory)
        {
            _cubePool = cubePool;
            _registry = registryFactory.Create(this);
            _cubeMergeController = mergeControllerFactory.Create(this);
        }

        private void Awake()
        {
            _rigidBody = GetComponent<Rigidbody>();
        }
        
        public void OnCollisionEnter(Collision collision)
        {
            _cubeMergeController.HandleCollision(collision);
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
