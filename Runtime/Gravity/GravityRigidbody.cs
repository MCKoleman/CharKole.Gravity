using System;
using UnityEngine;
using CharKole.Logging;

namespace CharKole.Gravity
{
    /// <summary>
    /// Controller for custom gravity rigidbodies. 
    /// Applies gravity to non-controlled rigidbodies and enables sleeping to reduce physics calculations on static objects.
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
    [RequireComponent(typeof(Rigidbody))]
    public class GravityRigidbody : LoggableMonoBehaviour
    {
        [SerializeField]
        protected bool enableSleeping = false;

        private Rigidbody rb;
        private float asleepTimer;

        private const float SLEEP_TIME = 1.0f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
        }

        private void FixedUpdate()
        {
            // Don't apply gravity if body is asleep
            if (IsAsleep())
            {
                return;
            }
            rb.AddForce(GravitySystem.GetGravity(rb.position), ForceMode.Acceleration);
        }

        /// <summary>
        /// Checks if the body is asleep. If sleep is enabled, applies timer to move body to sleep.
        /// </summary>
        /// <returns>Whether the body is asleep.</returns>
        private bool IsAsleep()
        {
            // If sleep is not enabled, the body will never be asleep
            if (!enableSleeping)
            {
                return false;
            }

            // If body is asleep, reset sleep timer
            if (rb.IsSleeping())
            {
                asleepTimer = 0.0f;
                return true;
            }

            // If the body is moving, it can't be asleep
            if (rb.linearVelocity.sqrMagnitude >= 0.0001f)
            {
                asleepTimer = 0.0f;
                return false;
            }

            // Apply sleep timer. If the body is still for the sleep time, count it as asleep
            asleepTimer += Time.fixedDeltaTime;
            return asleepTimer >= SLEEP_TIME;
        }
    }
}
