using System;
using UnityEngine;

namespace CharKole.Gravity
{
    /// <summary>
    /// Gravity source for a plane (ground). Equivalent to built-in gravity, but can be mixed with other sources.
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
    public class GravitySourcePlane : BaseGravitySource
    {
        [Header("Gravity Plane")]
        [SerializeField]
        protected float gravityForce = 9.81f;
        [SerializeField]
        protected float gravityRange = 1.0f;

        public override Vector3 GetGravity(Vector3 position)
        {
            Vector3 upAxis = this.transform.up;
            float distance = Vector3.Dot(upAxis, position - this.transform.position);
            if (distance > gravityRange)
            {
                return Vector3.zero;
            }

            // If within the gravity range, apply inverse linear force dropoff.
            float gravity = -gravityForce;
            if (distance > 0.0f)
            {
                gravity *= 1.0f - distance / gravityRange;
            }
            return gravity * upAxis;
        }

        private void OnDrawGizmos()
        {
            Vector3 scale = this.transform.localScale;
            scale.y = gravityRange;
            Gizmos.matrix = Matrix4x4.TRS(this.transform.position, this.transform.rotation, scale);
            Vector3 size = new Vector3(1.0f, 0.0f, 1.0f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(Vector3.zero, size);
            if (gravityRange > 0.0f)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireCube(Vector3.up, size);
            }
        }
    }
}
