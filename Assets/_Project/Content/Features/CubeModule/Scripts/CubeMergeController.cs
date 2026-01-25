using Project.Core.ObjectRegistryModule;
using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeMergeController
    {
        private readonly CubeTypeFactory _cubeTypeFactory;
        private readonly CubeContext _context;
        private readonly CubeConfig _cubeConfig;
        private readonly SignalBus _signalBus;
        private readonly IObjectRegistry<CubeContext> _registry;
        
        public CubeMergeController(
            CubeContext context, 
            CubeTypeFactory cubeTypeFactory,
            CubeConfig config,
            SignalBus signalBus,
            IObjectRegistry<CubeContext> registry)
        {
            _cubeTypeFactory = cubeTypeFactory;
            _signalBus = signalBus;
            _cubeConfig = config;
            _registry = registry;
            _context = context;
        }
        
        public void HandleCollision(Collision collision)
        {
            if (!collision.gameObject.activeInHierarchy)
                return;
            
            if (!collision.transform.TryGetComponent<CubeContext>(out var cubeContext))
                return;
            
            if (cubeContext.Type.Number != _context.Type.Number)
                return;
            
            float impulseEstimate =
                collision.relativeVelocity.sqrMagnitude *
                _context.RigidBody.mass;
            
            if (impulseEstimate  < _cubeConfig.MinSqrImpulseToMerge)
                return;
            
            Merge(cubeContext);
            
            // WHY I DON'T USE HERE collision.impulse: 
            // collision.impulse is unreliable for gameplay logic:
            // it can be zero for continuous contacts, low-speed collisions,
            // kinematic rigidbodies, or when the physics solver resolves
            // the collision without generating an impulse.
            // relativeVelocity is always available and better represents
            // the actual impact strength between objects.
        }

        private void Merge(CubeContext cube)
        {
            if (
                Time.time - _context.LastMergeTime < _cubeConfig.MergeInterval ||
                Time.time - cube.LastMergeTime < _cubeConfig.MergeInterval
                )
                return;
            
            _context.LastMergeTime = Time.time;
            _context.Type = _cubeTypeFactory.Get(_context.Type.Number * 2);
            
            var nearest = _registry.FindNearest(
                _context.transform.position,
                item => item.transform.position,
                item => 
                    item.gameObject.activeInHierarchy && 
                    item.Type != null &&
                    item.Type.Number == _context.Type.Number &&
                    item != _context
            );
            
            var directionToNearest = nearest ? 
                (nearest.transform.position - _context.transform.position).normalized :
                Vector3.zero;
            directionToNearest.y = 0;
            
            var direction = (
                Vector3.up * _cubeConfig.UpTossWeight  + 
                directionToNearest * _cubeConfig.SideTossWeight
                ).normalized;
            
            _context.RigidBody.linearVelocity = Vector3.zero;
            _context.RigidBody.AddForce(direction * _cubeConfig.TossImpulse, ForceMode.Impulse);
            
            cube.Destroy();
            
            _signalBus.Fire(new CubeMergeSignal() {
                CubeType = _context.Type
            });
        }
        
        public class Factory : PlaceholderFactory<CubeContext, CubeMergeController> {}
    }
}
