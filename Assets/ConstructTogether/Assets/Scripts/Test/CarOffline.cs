using System;
using ConstructTogether.Assets.Scripts.Car.CarPhysics;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Test
{
    public class CarOffline : MonoBehaviour
    {
        private CarInputController _carInputController;
        [Header("Настройки")]
        public Rigidbody rb;
        public float moveForce = 800f;
        public float turnTorque = 300f;
        public static Action<Transform> OnSpawn;
        private Transform _transformToMove;
        [SerializeField] private Suspension[] suspensions;

        private void Start()
        {
            _carInputController = new CarInputController();
            _transformToMove = rb.transform;
        }

        void FixedUpdate()
        {
            float forward = _carInputController.move.ReadValue<Vector2>().y;
            float turn    = _carInputController.move.ReadValue<Vector2>().x;
            CmdSendInput(forward, turn);
        }
        

        void CmdSendInput(float forward, float turn)
        {
            rb.AddForce(_transformToMove.forward * forward * moveForce, ForceMode.Force);
            rb.AddTorque(_transformToMove.up * turn * turnTorque, ForceMode.Force);
        }
    }
}