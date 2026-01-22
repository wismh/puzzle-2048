using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project.Features.CubeModule
{
    public class OverflowBlueColorStrategy : IColorStrategy
    {
        private const float DarkeningStep = 0.08f;
        private const float HueShiftStrength = 0.15f;
        private const float BlueHue = 0.6f;
        private const float MinValue = 0.15f;

        public Color GetColor(int number, IReadOnlyList<CubeType> knownTypes)
        {
            var maxType = knownTypes
                .OrderBy(t => t.Number)
                .Last();

            int delta = number - maxType.Number;

            Color.RGBToHSV(maxType.Color, out float h, out float s, out float v);

            v = Mathf.Clamp(v - delta * DarkeningStep, MinValue, 1f);
            h = Mathf.Lerp(h, BlueHue, Mathf.Clamp01(delta * HueShiftStrength));

            return Color.HSVToRGB(h, s, v);
        }
    }
}
