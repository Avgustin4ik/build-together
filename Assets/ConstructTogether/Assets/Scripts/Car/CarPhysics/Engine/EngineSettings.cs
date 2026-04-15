using Sirenix.OdinInspector;
using UnityEngine;

namespace ConstructTogether.Assets.Scripts.Test
{
    [CreateAssetMenu(fileName = "NewEngineSettings", menuName = "ConstructTogether/EngineSettings")]
    public class EngineSettings : ScriptableObject
    {
        public float maxSpeed;
        public float acceleration;
        public float deceleration;
        
        [BoxGroup("Turn Speed")]
        public float steerStrength;
        [BoxGroup("Turn Speed")]
        public AnimationCurve turnSpeedCurve;
        
    }
    
}