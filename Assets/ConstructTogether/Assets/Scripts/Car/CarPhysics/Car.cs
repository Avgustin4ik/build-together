using System;
using ConstructTogether.Assets.Scripts.Test;
using Mirror;
using Sirenix.OdinInspector;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Car.CarPhysics
{
    public class Car : NetworkBehaviour
    {
        private CarInputController _carInputController;
        [Header("Настройки")]
        public Rigidbody rb;
        public static Action<Transform> OnSpawn;
        private Transform _transformToMove;
        [InlineEditor]
        [SerializeField] private Suspension[] suspensions;
        [InlineEditor]
        [SerializeField] private EngineSettings engineSettings;
        [SerializeField] private Transform enginePoint;

        private void Start()
        {
            _carInputController = new CarInputController();
            _transformToMove = rb.transform;
        }

        private Vector2 movementInput = Vector2.zero;
        private Vector3 localVelocity;

        private void FixedUpdate()
        {
            if(!isLocalPlayer) return;
            movementInput = _carInputController.move.ReadValue<Vector2>();
            CmdSendInput(movementInput.y, movementInput.x);
        }

        [Command]
        private void CmdSendInput(float forward, float turn)
        {
            Movement(forward, turn);
        }

        private void Movement(float forward, float turn)
        {
            Accelerate(forward);
            var velocityRatio = CalculateVelocity();
            Decelerate(velocityRatio);
            Turn(turn, velocityRatio);
        }

        private float CalculateVelocity()
        {
            localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
            var carVelocityRatio = localVelocity.z / engineSettings.maxSpeed;
            return carVelocityRatio;
        }

        private void Turn(float turn, float velocityRatio)
        {
            rb.AddTorque(engineSettings.steerStrength * turn * 
                         engineSettings.turnSpeedCurve.Evaluate(Mathf.Abs(velocityRatio)) * 
                         Mathf.Sign(velocityRatio) * rb.transform.up, 
                ForceMode.Acceleration);
        }

        private void Decelerate(float velocityRatio)
        {
            rb.AddForceAtPosition(engineSettings.deceleration * 
                                  Mathf.Abs(velocityRatio) 
                                  * -rb.transform.forward,
                enginePoint.position, 
                ForceMode.Acceleration);
        }

        private void Accelerate(float forward)
        {
            if(localVelocity.z >= engineSettings.maxSpeed) return;
            rb.AddForceAtPosition(engineSettings.acceleration * forward * rb.transform.forward,
                enginePoint.position,
                ForceMode.Acceleration);
        }


        private void OnDrawGizmos()
        {
            Debug.DrawRay(enginePoint.position, enginePoint.right * localVelocity.x, Color.red);
            Debug.DrawRay(enginePoint.position, enginePoint.up * localVelocity.y, Color.green);
            Debug.DrawRay(enginePoint.position, enginePoint.forward * localVelocity.z, Color.blue);
        }
    }
}