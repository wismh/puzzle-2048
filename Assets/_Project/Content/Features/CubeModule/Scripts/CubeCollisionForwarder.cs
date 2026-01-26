using UnityEngine;

namespace Project.Features.CubeModule
{
    public class CubeCollisionForwarder : MonoBehaviour
    {
        [SerializeField] private CubeContext _context;
        
        public void OnCollisionEnter(Collision collision)
        {
            _context.MergeController.HandleCollision(collision);
        }
        
        public void OnCollisionStay(Collision collision)
        {
            _context.MergeController.HandleCollision(collision);
        } 
    }
}
