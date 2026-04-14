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
        [SerializeField] 
        [InlineEditor]
        private SuspensionSettings suspensionSettings;
        public bool IsGrounded { get; private set; }
        private void FixedUpdate()
        {
            CalculateForce();
        }
        
        
        private void CalculateForce()
        {
            var suspensionForce = suspensionSettings.CalculateSuspensionForce(rayPoint, drivableLayer);
            if(suspensionForce == 0)
            {
                IsGrounded = false;
                return;
            }
            var springVelocity = carRigidbody.GetPointVelocity(rayPoint.position);
            var damperForce = suspensionSettings.CalculateDamperForce(rayPoint, springVelocity);
            var netForce = suspensionForce - damperForce;
            carRigidbody.AddForceAtPosition(rayPoint.up * netForce, rayPoint.position);
#if DEBUG
            if (suspensionForce != 0f)
            {
                Debug.DrawRay(rayPoint.position, rayPoint.up * netForce, Color.red);
                Debug.Log(netForce);
            }
#endif
        }

        private void OnDrawGizmos()
        {
            if(rayPoint == null)  return;
            Gizmos.color = Color.green;
            var totalRayLength = suspensionSettings.WheelRadius + suspensionSettings.RestLength;
            Gizmos.DrawRay(rayPoint.position, -rayPoint.up * totalRayLength);
            Gizmos.DrawSphere(rayPoint.position - rayPoint.up * (totalRayLength - suspensionSettings.WheelRadius), suspensionSettings.WheelRadius);
            
        }
    }
}