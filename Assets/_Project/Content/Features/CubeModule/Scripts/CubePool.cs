using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    public sealed class CubePool : MonoMemoryPool<CubeContext>
    {
        protected override void Reinitialize(CubeContext item)
        {
            item.View.TrailRenderer.emitting = false;
            
            var rd = item.GetComponent<Rigidbody>();
            rd.isKinematic = true;
            rd.linearVelocity = Vector3.zero;
            
            item.transform.rotation = Quaternion.identity;
            item.gameObject.SetActive(true);

            item.ShootTime = -1f;
        }

        protected override void OnDespawned(CubeContext item)
        {
            item.gameObject.SetActive(false);
            item.View.TrailRenderer.emitting = false;
        }
    }
}
