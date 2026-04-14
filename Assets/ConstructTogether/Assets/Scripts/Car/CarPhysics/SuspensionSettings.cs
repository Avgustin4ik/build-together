using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Car.CarPhysics
{
    [Serializable]
    [CreateAssetMenu(menuName = "ConstructTogether/Suspension")]
    public class SuspensionSettings : ScriptableObject
    {
        [SerializeField] private float springStiffness;

        public float SpringStiffness => springStiffness;

        public float RestLength => restLength;

        public float SpringTravel => springTravel;

        public float WheelRadius => wheelRadius;

        [SerializeField] private float restLength;
        [SerializeField] private float springTravel;
        [SerializeField] private float wheelRadius;
        [SerializeField] private float damperStiffness;
#if UNITY_EDITOR
        [FoldoutGroup("Editor handlers")]
        [SerializeField] Rigidbody carRigidbody;
        [FoldoutGroup("Editor handlers")]
        [SerializeField] [Range(0.2f,1f)] private float damperZeta;
        [FoldoutGroup("Editor handlers")]
        [Button]
        public void CalculateDamperStiffness()
        {
            damperStiffness = damperZeta * (2* Mathf.Sqrt(springStiffness*carRigidbody.mass));
        }
#endif
        public float CalculateSuspensionForce(Transform rayPoint, LayerMask drivable)
        {
            var maxLength = restLength + springTravel;
            var raycast = Physics.Raycast(rayPoint.position, -rayPoint.up, out var hit, maxLength + wheelRadius, drivable);
            if (!raycast) return 0f;
            var currentSpringLength = hit.distance - wheelRadius;
            var springCompression = (restLength - currentSpringLength) / springTravel;
            var springForce = springCompression * springStiffness;
            return springForce;
        }

        public float CalculateDamperForce(Transform rayPoint, Vector3 velocity)
        {
            var springVelocity = Vector3.Dot(velocity, rayPoint.up);
            var dampForce = damperStiffness * springVelocity;
            return dampForce;
        }
    }
}