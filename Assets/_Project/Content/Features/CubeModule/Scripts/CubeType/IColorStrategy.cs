using System.Collections.Generic;
using UnityEngine;
namespace Project.Features.CubeModule
{
    public interface IColorStrategy
    {
        Color GetColor(int number, IReadOnlyList<CubeType> baseTypes);
    }
}
