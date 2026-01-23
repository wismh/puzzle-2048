using UnityEngine;

namespace Project.Features.BoardModule
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Rigidbody _cube;
        [SerializeField] private Transform _startPoint;

        public Transform StartPoint => _startPoint;
        public Vector3 StartPosition => _startPoint.position;

        public void SetCurrentCube(Rigidbody cube)
        {
            if (!cube)
            {
                _cube = null;
                return;
            }
            
            _cube = cube;
            _cube.transform.SetParent(transform);
            _cube.transform.position = StartPosition;
        }
        
        public void SetCubePosition(Vector3 position)
        {
            if (!_cube)
                return;
            
            _cube.isKinematic = true;
            _cube.position = new Vector3(
                position.x, 
                _cube.position.y,
                _cube.position.z);
        }

        public void Shoot(float force)
        {
            _cube.isKinematic = false;
            _cube.linearVelocity = Vector3.zero;
            _cube.AddForce(_startPoint.forward * force, ForceMode.Impulse);
            SetCurrentCube(null);
        }
    }
}
