using UnityEngine;

namespace Project.Features.CubeModule
{
    [CreateAssetMenu(menuName = "Project/CubeModule/Config", fileName = "CubeConfig_Default")]    
    public class CubeConfig : ScriptableObject
    {
        [field: SerializeField] public float MinSqrImpulseToMerge { get; private set; }
        [field: SerializeField] public float TossImpulse { get; private set; }
    }
}
