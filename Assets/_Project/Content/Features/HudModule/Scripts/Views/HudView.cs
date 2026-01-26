using UnityEngine;
namespace Project.Features.HudModule
{
    public class HudView : MonoBehaviour
    {
        [field: SerializeField] public ScoreView ScoreView { get; private set; }
    }
}
