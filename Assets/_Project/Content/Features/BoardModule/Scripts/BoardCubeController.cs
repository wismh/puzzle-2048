using System;
using Project.Core.InputModule;
using UnityEngine;
using Zenject;

namespace Project.Features.BoardModule
{
    public class BoardCubeController 
    {
        public event Action OnShoot;
        
        private readonly BoardView _view;
        private readonly Camera _camera;
        private readonly InputManager _inputManager;
        
        private bool _isDragging;
        
        public BoardCubeController(
            BoardView boardView,
            InputManager inputManager,
            Camera camera
            )
        {
            _camera = camera;
            _view = boardView;
            _inputManager = inputManager;
            
            Initialize();
        }

        ~BoardCubeController()
        {
            Dispose();
        }
        
        public void Initialize()
        {
            _inputManager.OnDrag += Drag;
            _inputManager.OnRelease += Release;
        }
        
        public void Dispose()
        {
            _inputManager.OnDrag -= Drag;
            _inputManager.OnRelease -= Release;
        }

        private void Drag(Vector2 screenPosition)
        {
            _isDragging = true;
            
            var worldPosition = _camera.ScreenToWorldPoint(
                new (screenPosition.x, screenPosition.y, 10)
            );
            
            var clamped = Clamp(worldPosition);
            _view.SetCubePosition(clamped);
        }

        private void Release()
        {
            if (!_isDragging)
                return;

            _isDragging = false;

            var direction = _view.StartPosition - _view.CubePosition;
            _view.Shoot(direction);   
            
            OnShoot?.Invoke();
        }
        
        private Vector3 Clamp(Vector3 pos)
        {
            var offset = pos - _view.StartPosition;
            offset = Vector3.ClampMagnitude(offset, _view.MaxStretch);
            return _view.StartPosition + offset;
        }
        
        public class Factory : PlaceholderFactory<BoardView, BoardCubeController> {}
    }
}
