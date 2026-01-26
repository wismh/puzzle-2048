using Project.Features.CubeModule;
using UnityEngine;

namespace Project.Features.BoardModule
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Transform _startPoint;
        
        private CubeContext _cube;

        public Transform StartPoint => _startPoint;
        public Vector3 StartPosition => _startPoint.position;
        public bool IsCharged => _cube;

        public void SetCurrentCube(CubeContext cube)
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
            
            _cube.RigidBody.isKinematic = true;
            _cube.transform.position = new Vector3(
                position.x, 
                _cube.transform.position.y,
                _cube.transform.position.z);
        }

        public void Shoot(float force)
        {
            if (!_cube)
                return;
            
            _cube.RigidBody.isKinematic = false;
            _cube.RigidBody.linearVelocity = Vector3.zero;
            _cube.RigidBody.AddForce(_startPoint.forward * force, ForceMode.Impulse);
            _cube.View.TrailRenderer.emitting = true;
            _cube.ShootTime = Time.time;
            SetCurrentCube(null);
        }
    }
}
