using System;
using Mirror;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Car.CarPhysics
{
    public class Car : NetworkBehaviour
    {
        private CarInputController _carInputController;
        [Header("Настройки")]
        public Rigidbody rb;
        public float moveForce = 800f;
        public float turnTorque = 300f;
        public static Action<Transform> OnSpawn;
        private Transform _transformToMove;

        private void Start()
        {
            _carInputController = new CarInputController();
            _transformToMove = rb.transform;
            if(isLocalPlayer) OnSpawn?.Invoke(_transformToMove); 
        }

        void FixedUpdate()
        {
            if (!isLocalPlayer) return;                    // только свой игрок
            
            float forward = _carInputController.move.ReadValue<Vector2>().y;
            float turn    = _carInputController.move.ReadValue<Vector2>().x;
            
            CmdSendInput(forward, turn);
        }

        [Command]   // выполняется ТОЛЬКО на сервере
        void CmdSendInput(float forward, float turn)
        {
            rb.AddForce(_transformToMove.forward * forward * moveForce, ForceMode.Force);
            rb.AddTorque(_transformToMove.up * turn * turnTorque, ForceMode.Force);
        }
    }
}