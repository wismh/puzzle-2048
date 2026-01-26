using TMPro;
using UnityEngine;

namespace Project.Features.HudModule
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        private string _pattern;

        private void Awake()
        {
            _pattern = _label.text;
            SetScore(0);
        }

        public void SetScore(int score)
        {
            _label.text = _pattern.Replace("{}", score.ToString());
        }
    }
}
