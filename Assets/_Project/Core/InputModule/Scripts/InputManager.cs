using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Project.Core.InputModule
{
    public class InputManager : IInitializable, IDisposable
    {
        public event Action<Vector2> OnDrag;
        public event Action OnRelease;
        
        private readonly InputActions_Default _actions = new();

        public void Initialize()
        {
            _actions.Enable();
            
            _actions.Player.Press.started += OnPressStarted;
            _actions.Player.Press.canceled += OnPressCanceled;
        }
        
        public void Dispose()
        {
            _actions.Player.Press.started -= OnPressStarted;
            _actions.Player.Press.canceled -= OnPressCanceled;
            
            _actions.Disable();
        }
        
        private void OnPressStarted(InputAction.CallbackContext ctx)
        {
            _actions.Player.Position.performed += OnPosition;
        }

        private void OnPressCanceled(InputAction.CallbackContext ctx)
        {
            _actions.Player.Position.performed -= OnPosition;
            OnRelease?.Invoke();
        }

        private void OnPosition(InputAction.CallbackContext ctx)
        {
            OnDrag?.Invoke(ctx.ReadValue<Vector2>());
        }
    }
}
