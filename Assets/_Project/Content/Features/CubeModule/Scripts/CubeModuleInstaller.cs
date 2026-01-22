using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Project.Features.CubeModule
{
    [CreateAssetMenu(menuName = "Project/CubeModule/Installer", fileName = "CubeModuleInstaller")]    
    public class CubeModuleInstaller : ScriptableObjectInstaller<CubeModuleInstaller>
    {
        [field: SerializeField] public List<CubeType> BaseTypes { get; private set; }
        
        public override void InstallBindings()
        {
            Container.Bind<IColorStrategy>()
                .To<OverflowBlueColorStrategy>()
                .AsSingle();

            Container.Bind<CubeTypeFactory>()
                .AsSingle()
                .WithArguments(BaseTypes.AsReadOnly());
        }
    }
}
