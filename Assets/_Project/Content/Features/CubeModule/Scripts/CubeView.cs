using UnityEngine;

namespace Project.Features.CubeModule
{
    public class CubeView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _meshRenderer;
        
        public void SetType(CubeType type)
        {
            _meshRenderer.material.color = type.Color;
        }
    }
}