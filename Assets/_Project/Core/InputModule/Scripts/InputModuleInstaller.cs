using UnityEngine;
using Zenject;

namespace Project.Core.InputModule
{
    [CreateAssetMenu(menuName = "Project/InputModuleInstaller", fileName = "InputModuleInstaller")]
    public class InputModuleInstaller : ScriptableObjectInstaller<InputModuleInstaller>
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<InputManager>()
                .AsSingle()
                .NonLazy();
        }
    }
}