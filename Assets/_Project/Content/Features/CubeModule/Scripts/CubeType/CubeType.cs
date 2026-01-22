using UnityEngine;

namespace Project.Features.CubeModule
{
    [CreateAssetMenu(menuName = "Project/CubeModule/CubeType", fileName = "CubeType.asset")]    
    public class CubeType : ScriptableObject
    {
        [field: SerializeField] public int Number { get; private set; }
        [field: SerializeField] public Color Color { get; private set; }

        public void Init(int number, Color color)
        {
            Number = number;
            Color = color;
        }
    }
}
