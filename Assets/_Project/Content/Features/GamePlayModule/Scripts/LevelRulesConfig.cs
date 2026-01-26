using UnityEngine;

namespace Project.Features.GamePlayModule
{
    [CreateAssetMenu(menuName = "Project/Game Flow/Level Rules", fileName = "LevelRules_default")]
    public class LevelRulesConfig : ScriptableObject
    {
        [field: SerializeField] public float TimeAfterSpawnToCheckDeathLine { get; private set; }
        [field: SerializeField] public int NumberToWin { get; private set; }
    }
}
