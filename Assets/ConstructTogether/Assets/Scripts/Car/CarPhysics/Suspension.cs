using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Car.CarPhysics
{
    public class Suspension : MonoBehaviour
    {
        [SerializeField] private Rigidbody carRigidbody;
        [SerializeField] private Transform rayPoint;
        [Header("Settings")]
        [SerializeField] private LayerMask drivableLayer;
        [SerializeField] [InlineEditor]
        private SuspensionSettings suspensionSettings;

        private void FixedUpdate()
        {
            CalculateForce();
        }


        private void CalculateForce()
        {
            var forceToApply = suspensionSettings.CalculateSuspensionForce(rayPoint, drivableLayer);
            carRigidbody.AddForceAtPosition(rayPoint.up * forceToApply, rayPoint.position);
#if DEBUG
            if(forceToApply != 0f) Debug.DrawRay(rayPoint.position, rayPoint.up * forceToApply, Color.red);
#endif
        }

        private void OnDrawGizmos()
        {
            if(rayPoint == null)  return;
            
            Gizmos.color = Color.green;
            var totalRayLength = suspensionSettings.WheelRadius + suspensionSettings.RestLength;
            Gizmos.DrawRay(rayPoint.position, -rayPoint.up * totalRayLength);
            Gizmos.DrawSphere(rayPoint.position - rayPoint.up * totalRayLength, suspensionSettings.WheelRadius);
            
        }
    }
}