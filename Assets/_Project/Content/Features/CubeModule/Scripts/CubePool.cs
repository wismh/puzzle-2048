using Zenject;

namespace Project.Features.CubeModule
{
    public sealed class CubePool : MonoMemoryPool<CubeContext>
    {
        protected override void Reinitialize(CubeContext item)
        {
            item.gameObject.SetActive(true);
        }

        protected override void OnDespawned(CubeContext item)
        {
            item.gameObject.SetActive(false);
        }
    }
}
