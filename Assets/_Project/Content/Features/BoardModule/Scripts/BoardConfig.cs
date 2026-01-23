using UnityEngine;
namespace Project.Features.BoardModule
{
    [CreateAssetMenu(menuName = "Project/BoardModule/Config", fileName = "BoardConfig_Default")]    
    public class BoardConfig : ScriptableObject
    {
        [field: SerializeField] public int SpawnDelay { get; private set; }
        [field: SerializeField] public float Force { get; private set; }
        [field: SerializeField] public float MaxStretch { get; private set; }
    }
}
