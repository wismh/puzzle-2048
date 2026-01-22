using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeContext : MonoBehaviour
    {
        [SerializeField] private CubeView _view;
        
        private CubeType _type;
        private CubeMergeController _cubeMergeController;
        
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
        public void InjectDependencies(CubeMergeController.Factory mergeControllerFactory)
        {
            _cubeMergeController = mergeControllerFactory.Create(this);
        }

        public void OnCollisionEnter(Collision collision)
        {
            _cubeMergeController.OnCollisionEnter(collision);
        }
    }
}
