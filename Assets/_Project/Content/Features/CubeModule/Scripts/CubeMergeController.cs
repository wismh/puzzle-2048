using Project.Core.ObjectRegistryModule;
using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public class CubeMergeController
    {
        private readonly CubeTypeFactory _cubeTypeFactory;
        private readonly CubeContext _context;
        private readonly CubeConfig _config;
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
            _config = config;
            _registry = registry;
            _context = context;
        }
        
        public void HandleCollision(Collision collision)
        {
            if (!collision.gameObject.activeInHierarchy)
                return;
            
            if (!collision.transform.TryGetComponent<CubeContext>(out var other))
                return;
            
            if (other.Type.Number != _context.Type.Number)
                return;
            
            if (!HasEnoughImpact(collision))
                return;

            if (!CanMerge(other))
                return;
            
            Merge(other);
        }
        
        private bool HasEnoughImpact(Collision collision)
        {
            float impulseEstimate =
                collision.relativeVelocity.sqrMagnitude *
                _context.RigidBody.mass;
            
            return impulseEstimate >= _config.MinSqrImpulseToMerge;
            // WHY I DON'T USE HERE collision.impulse: 
            // collision.impulse is unreliable for gameplay logic:
            // it can be zero for continuous contacts, low-speed collisions,
            // kinematic rigidbodies, or when the physics solver resolves
            // the collision without generating an impulse.
            // relativeVelocity is always available and better represents
            // the actual impact strength between objects.
        }
        
        private bool CanMerge(CubeContext other)
        {
            float time = Time.time;

            return
                time - other.LastMergeTime > _config.MergeInterval &&
                time - _context.LastMergeTime > _config.MergeInterval;
        }
        
        private void Merge(CubeContext other)
        {
            _context.LastMergeTime = Time.time;
            other.LastMergeTime = Time.time;

            ApplyMergeResult();
            TossAfterMerge();
            DestroyMergedCube(other);
            NotifyMerged();
        }

        private void ApplyMergeResult()
        {
            int nextNumber = _context.Type.Number * 2;
            _context.Type = _cubeTypeFactory.Get(nextNumber);
        }

        private void TossAfterMerge()
        {
            var directionToNearest = GetDirectionToNearestSameCube();
            
            var tossDirection =
                (Vector3.up * _config.UpTossWeight +
                    directionToNearest * _config.SideTossWeight)
                .normalized;
            
            _context.RigidBody.linearVelocity = Vector3.zero;
            _context.RigidBody.AddForce(
                tossDirection * _config.TossImpulse,
                ForceMode.Impulse);
        }
        
        private Vector3 GetDirectionToNearestSameCube()
        {
            var nearest = _registry.FindNearest(
                _context.transform.position,
                item => item.transform.position,
                item =>
                    item.gameObject.activeInHierarchy &&
                    item.Type != null &&
                    item.Type.Number == _context.Type.Number &&
                    item != _context
            );
            
            if (!nearest)
                return Vector3.zero;
            
            var direction = nearest.transform.position - _context.transform.position;
            direction.y = 0;
            
            return direction.normalized;
        }
        
        private void DestroyMergedCube(CubeContext other)
        {
            other.Despawn();
        }

        private void NotifyMerged()
        {
            _signalBus.Fire(new CubeMergeSignal
            {
                CubeType = _context.Type
            });
        }
        
        public class Factory : PlaceholderFactory<CubeContext, CubeMergeController> {}
    }
}
