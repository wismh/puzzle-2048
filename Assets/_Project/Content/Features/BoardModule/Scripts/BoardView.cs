using UnityEngine;

namespace Project.Features.BoardModule
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Rigidbody _cube;
        [SerializeField] private float _force = 20f;
        [SerializeField] private float _maxStretch = 2f;
        [SerializeField] private Transform _startPoint;

        public Transform StartPoint => _startPoint;
        public Vector3 StartPosition => _startPoint.position;
        public Vector3 CubePosition => _cube.position;
        public float MaxStretch => _maxStretch;

        public void SetCurrentCube(Rigidbody cube)
        {
            _cube = cube;
            _cube.transform.SetParent(transform);
            _cube.transform.position = StartPosition;
        }
        
        public void SetCubePosition(Vector3 position)
        {
            _cube.isKinematic = true;
            _cube.position = new Vector3(
                position.x, 
                _cube.position.y,
                _cube.position.z);
        }

        public void Shoot(Vector3 direction)
        {
            _cube.isKinematic = false;
            _cube.linearVelocity = Vector3.zero;
            _cube.AddForce(direction * _force, ForceMode.Impulse);
        }
    }
}
