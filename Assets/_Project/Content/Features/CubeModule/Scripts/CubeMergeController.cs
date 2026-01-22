using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeMergeController
    {
        private readonly CubeTypeFactory _cubeTypeFactory;
        private readonly CubeContext _context;
        
        public CubeMergeController(CubeContext context, CubeTypeFactory cubeTypeFactory)
        {
            _cubeTypeFactory = cubeTypeFactory;
            _context = context;
        }
        
        public void OnCollisionEnter(Collision collision)
        {
            if (!collision.transform.TryGetComponent<CubeContext>(out var cubeContext))
                return;
            
            if (cubeContext.Type.Number == _context.Type.Number)
                Merge(cubeContext);
        }

        private void Merge(CubeContext cube)
        {
            Object.Destroy(cube.gameObject);   
            _context.Type = _cubeTypeFactory.Get(_context.Type.Number * 2);
        }
        
        public class Factory : PlaceholderFactory<CubeContext, CubeMergeController> {}
    }
}
