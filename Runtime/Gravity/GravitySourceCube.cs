using System;
using UnityEngine;
using CharKole.Utils.Math;

namespace CharKole.Gravity
{
    /// <summary>
    /// Gravity source for a cube (room/interior). Character will be drawn to the nearest bounds of the cube.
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
    public class GravitySourceCube : BaseGravitySource
    {
        [SerializeField]
        protected float gravityForce = 9.81f;
        [SerializeField]
        protected Vector3 boundaryDistance = Vector3.one;
        [SerializeField, Min(0.0f)]
        protected float innerDistance = 0.0f;
        [SerializeField, Min(0.0f)]
        protected float outerDistance = 0.0f;
        [SerializeField, Min(0.0f)]
        protected float innerFalloffDistance = 0.0f;
        [SerializeField, Min(0.0f)]
        protected float outerFalloffDistance = 0.0f;

        private float innerFalloffFactor;
        private float outerFalloffFactor;

        protected void Awake()
        {
            OnValidate();
        }

        protected void OnValidate()
        {
            boundaryDistance = Vector3.Max(boundaryDistance, Vector3.zero);
            float maxInner = Mathf.Min(boundaryDistance.x, boundaryDistance.y, boundaryDistance.z);
            innerDistance = Mathf.Min(innerDistance, maxInner);
            innerFalloffDistance = Mathf.Max(Mathf.Min(innerFalloffDistance, maxInner), innerDistance);
            outerFalloffDistance = Mathf.Max(outerFalloffDistance, outerDistance);

            innerFalloffFactor = 1.0f / (innerFalloffDistance - innerDistance);
            outerFalloffFactor = 1.0f / (outerFalloffDistance - outerDistance);
        }

        public override Vector3 GetGravity(Vector3 position)
        {
            Vector3 vector = Vector3.zero;
            position = this.transform.InverseTransformDirection(position - this.transform.position);

            // Count how many bounds the position is outside of
            int outsideCount = 0;
            outsideCount += CheckOutsideBounds(position.x, boundaryDistance.x, out vector.x);
            outsideCount += CheckOutsideBounds(position.y, boundaryDistance.y, out vector.y);
            outsideCount += CheckOutsideBounds(position.z, boundaryDistance.z, out vector.z);

            // If outside any bounds (x,y,z), apply a simplified gravity model
            if (outsideCount > 0)
            {
                float distance = outsideCount == 1 ? Mathf.Abs(vector.x + vector.y + vector.z) : vector.magnitude;
                if (distance > outerFalloffDistance)
                {
                    return Vector3.zero;
                }

                // If within gravity bounds, apply exponential falloff
                float gravity = gravityForce / distance;
                if (distance > outerDistance)
                {
                    gravity *= 1.0f - (distance - outerDistance) * outerFalloffFactor;
                }
                return this.transform.TransformDirection(gravity * vector);
            }

            // If inside the cube, find the nearest bound and apply gravity pointing to the bound
            Vector3 distances = boundaryDistance - MathUtils.Abs(position);
            if (distances.x < distances.y)
            {
                if (distances.x < distances.z)
                {
                    vector.x = GetGravityComponent(position.x, distances.x);
                }
                else
                {
                    vector.z = GetGravityComponent(position.z, distances.z);
                }
            }
            else if (distances.y < distances.z)
            {
                vector.y = GetGravityComponent(position.y, distances.y);
            }
            else
            {
                vector.z = GetGravityComponent(position.z, distances.z);
            }
            return this.transform.TransformDirection(vector);
        }

        private int CheckOutsideBounds(float pos, float bound, out float valueInBounds)
        {
            if (pos > bound)
            {
                valueInBounds = bound - pos;
                return 1;
            }
            else if (pos < -bound)
            {
                valueInBounds = -bound - pos;
                return 1;
            }

            valueInBounds = 0.0f;
            return 0;
        }

        private float GetGravityComponent(float coordinate, float distance)
        {
            if (distance > innerFalloffDistance)
            {
                return 0.0f;
            }

            float gravity = gravityForce;
            if (distance > innerDistance)
            {
                gravity *= 1.0f - (distance - innerDistance) * innerFalloffFactor;
            }
            return coordinate > 0.0f ? -gravity : gravity;
        }

        private void OnDrawGizmos()
        {
            Gizmos.matrix = Matrix4x4.TRS(this.transform.position, this.transform.rotation, Vector3.one);
            if (innerFalloffDistance > innerDistance)
            {
                Gizmos.color = Color.cyan;
                Vector3 size = 2.0f * (boundaryDistance - innerFalloffDistance * Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, size);
            }
            if (innerDistance > 0.0f)
            {
                Gizmos.color = Color.yellow;
                Vector3 size = 2.0f * (boundaryDistance - innerDistance * Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, size);
            }

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(Vector3.zero, 2.0f * boundaryDistance);
            if (outerDistance > 0.0f)
            {
                Gizmos.color = Color.yellow;
                DrawGizmosOuterCube(outerDistance);
            }
            if (outerFalloffDistance > outerDistance)
            {
                Gizmos.color = Color.cyan;
                DrawGizmosOuterCube(outerFalloffDistance);
            }
        }

        private void DrawGizmosOuterCube(float distance)
        {
            Vector3 a, b, c, d;
            a.y = b.y = boundaryDistance.y;
            d.y = c.y = -boundaryDistance.y;
            b.z = c.z = boundaryDistance.z;
            d.z = a.z = -boundaryDistance.z;
            a.x = b.x = c.x = d.x = boundaryDistance.x + distance;
            DrawGizmosRect(a, b, c, d);
            a.x = b.x = c.x = d.x = -a.x;
            DrawGizmosRect(a, b, c, d);

            a.x = d.x = boundaryDistance.x;
            b.x = c.x = -boundaryDistance.x;
            a.z = b.z = boundaryDistance.z;
            c.z = d.z = -boundaryDistance.z;
            a.y = b.y = c.y = d.y = boundaryDistance.y + distance;
            DrawGizmosRect(a, b, c, d);
            a.y = b.y = c.y = d.y = -a.y;
            DrawGizmosRect(a, b, c, d);

            a.x = d.x = boundaryDistance.x;
            b.x = c.x = -boundaryDistance.x;
            a.y = b.y = boundaryDistance.y;
            c.y = d.y = -boundaryDistance.y;
            a.z = b.z = c.z = d.z = boundaryDistance.z + distance;
            DrawGizmosRect(a, b, c, d);
            a.z = b.z = c.z = d.z = -a.z;
            DrawGizmosRect(a, b, c, d);

            // Scale distance by sqrt(1/3)
            float sqrtOneThird = 0.5773502692f;
            distance *= sqrtOneThird;

            Vector3 size = 2.0f * (boundaryDistance + distance * Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, size);
        }

        private void DrawGizmosRect(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, d);
            Gizmos.DrawLine(d, a);
        }
    }
}
