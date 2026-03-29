using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Common
{
    public class FollowingCamera : MonoBehaviour
    {
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0, 5f, -5f);

        [Header("Dead Zone")]
        [SerializeField] private float deadZoneWidth = 2f;
        [SerializeField] private float deadZoneHeight = 2f;

        private Vector3 velocity = Vector3.zero;

        private void Start()
        {
            Car.CarPhysics.Car.OnSpawn += target => cameraTarget  = target;
        }

        private void LateUpdate()
        {
            if (cameraTarget == null) return;

            Vector3 targetPosition = cameraTarget.position + offset;
            Vector3 currentPosition = transform.position;

            float distanceX = Mathf.Abs(targetPosition.x - currentPosition.x);
            float distanceZ = Mathf.Abs(targetPosition.z - currentPosition.z);

            if (distanceX > deadZoneWidth || distanceZ > deadZoneHeight)
            {
                Vector3 smoothedPosition = Vector3.SmoothDamp(
                    currentPosition, 
                    targetPosition, 
                    ref velocity, 
                    1f / smoothSpeed
                );

                transform.position = smoothedPosition;
            }
        }
    }
}