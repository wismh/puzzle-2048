using UnityEngine;

namespace Project.Features.CubeModule
{
    public class CubeView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        
        private static readonly int k_tileIndexId = Shader.PropertyToID("_TileIndex");
        
        private MaterialPropertyBlock _mpb;
    
        private void Awake() 
        {
            _mpb = new MaterialPropertyBlock();
        }
        
        public void SetType(CubeType type)
        {
            _meshRenderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(k_tileIndexId, type.TileId);
            _meshRenderer.SetPropertyBlock(_mpb);
        }
    }
}