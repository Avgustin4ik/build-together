using UnityEngine.InputSystem;

namespace ConstructTogether.Assets.Scripts.Car.CarPhysics
{
    public class CarInputController
    {
        public InputAction move = InputSystem.actions.FindAction("Move");
        public InputAction rotate = InputSystem.actions.FindAction("Rotate");
        public InputAction interact = InputSystem.actions.FindAction("Interact");
        public InputAction reset = InputSystem.actions.FindAction("Reset");
    }
}