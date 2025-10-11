using System;
using UnityEngine;

namespace CharKole.Gravity
{
    /// <summary>
    /// Gravity source for a sphere (planet/moon/star).
    /// 
    /// <br/>
    /// <br/>
    /// Modified from:
    /// <br/>
    /// Unity Movement Tutorials by Jasper Flick
    /// https://catlikecoding.com/unity/tutorials/movement/
    /// <br/>
    /// Original License: MIT-0 and CC BY-NC-SA 4.0
    /// You can use the content without restriction. 
    /// You do not have to include a license file in your project. 
    /// You also do not have to give me credit, but I sure appreciate it if you do.
    /// </summary>
    public class GravitySourceSphere : BaseGravitySource
    {
        [Header("Gravity Sphere")]
        [SerializeField]
        protected float gravityForce = 9.81f;
        [SerializeField, Min(0.0f)]
        protected float innerRadius = 5.0f;
        [SerializeField, Min(0.0f)]
        protected float outerRadius = 10.0f;
        [SerializeField, Min(0.0f)]
        protected float innerFalloffRadius = 1.0f;
        [SerializeField, Min(0.0f)]
        protected float outerFalloffRadius = 15.0f;

        private float innerFalloffFactor;
        private float outerFalloffFactor;

        protected void Awake()
        {
            OnValidate();
        }

        protected void OnValidate()
        {
            innerFalloffRadius = Mathf.Max(innerFalloffRadius, 0.0f);
            innerRadius = Mathf.Max(innerRadius, innerFalloffRadius);
            outerRadius = Mathf.Max(outerRadius, innerRadius);
            outerFalloffRadius = Mathf.Max(outerFalloffRadius, outerRadius);

            innerFalloffFactor = 1.0f / (innerRadius - innerFalloffRadius);
            outerFalloffFactor = 1.0f / (outerFalloffRadius - outerRadius);
        }

        public override Vector3 GetGravity(Vector3 position)
        {
            Vector3 deltaPos = this.transform.position - position;
            float distance = deltaPos.magnitude;

            // Don't apply gravity outside of the sphere bounds
            if (distance > outerFalloffRadius || distance < innerFalloffRadius)
            {
                return Vector3.zero;
            }

            float gravity = gravityForce / distance;
            if (distance > outerRadius)
            {
                gravity *= 1.0f - (distance - outerRadius) * outerFalloffFactor;
            }
            else if (distance < innerRadius)
            {
                gravity *= 1.0f - (innerRadius - distance) * innerFalloffFactor;
            }
            return gravity * deltaPos;
        }

        private void OnDrawGizmos()
        {
            Vector3 pos = this.transform.position;
            if (innerFalloffRadius > 0.0f && innerFalloffRadius < innerRadius)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(pos, innerFalloffRadius);
            }

            Gizmos.color = Color.yellow;
            if (innerFalloffRadius > 0.0f && innerRadius < outerRadius)
            {
                Gizmos.DrawWireSphere(pos, innerRadius);
            }

            Gizmos.DrawWireSphere(pos, outerRadius);
            if (outerFalloffRadius > outerRadius)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(pos, outerFalloffRadius);
            }
        }
    }
}
