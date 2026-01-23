using System.Collections.Generic;
using UnityEngine;

namespace Project.Features.CubeModule
{
    public sealed class CubeTypeFactory
    {
        private readonly IReadOnlyList<CubeType> _baseTypes;
        private readonly IColorStrategy _colorStrategy;
        private readonly Dictionary<int, CubeType> _cache = new();

        public CubeTypeFactory(
            IReadOnlyList<CubeType> baseTypes,
            IColorStrategy colorStrategy)
        {
            _baseTypes = baseTypes;
            _colorStrategy = colorStrategy;

            foreach (var type in _baseTypes)
                _cache.Add(type.Number, type);
        }

        public CubeType Get(int number)
        {
            if (_cache.TryGetValue(number, out var cached))
                return cached;

            var color = _colorStrategy.GetColor(number, _baseTypes);

            var type = ScriptableObject.CreateInstance<CubeType>();
            type.Init(number, color);

            _cache[number] = type;
            return type;
        }
    }
}
