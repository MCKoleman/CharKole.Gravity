using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharKole.Gravity
{
    /// <summary>
    /// Gravity system Singleton for registering and calculating gravity.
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
    public static class GravitySystem
    {
        private static List<BaseGravitySource> sources = new List<BaseGravitySource>();

        public static bool IsDefaultGravity = sources.Count == 0;

        /// <summary>
        /// Register the given gravity source to include it in physics calculations.
        /// </summary>
        /// <param name="source">Gravity source</param>
        public static void Register(BaseGravitySource source)
        {
            Debug.Assert(!sources.Contains(source), "[CharKole.Gravity.GravitySystem]: Tried to register duplicate gravity source!", source);
            sources.Add(source);
        }

        /// <summary>
        /// Unregister the given gravity source to exclude it in physics calculations.
        /// </summary>
        /// <param name="source">Gravity source</param>
        public static void Unregister(BaseGravitySource source)
        {
            Debug.Assert(!sources.Contains(source), "[CharKole.Gravity.GravitySystem]: Tried to unregister unknown gravity source!", source);
            sources.Remove(source);
        }

        /// <summary>
        /// Get the cumulative gravity at the given position, applying forces from all active gravity sources.
        /// </summary>
        /// <param name="position">Position to get gravity for</param>
        /// <returns>Gravity at the position.</returns>
        public static Vector3 GetGravity(Vector3 position)
        {
            // If no sources are defined, use default gravity
            if (IsDefaultGravity)
            {
                return DefaultGravity();
            }

            Vector3 gravity = Vector3.zero;
            for (int i = 0; i < sources.Count; i++)
            {
                gravity += sources[i].GetGravity(position);
            }
            return gravity;
        }

        /// <summary>
        /// Get the cumulative gravity at the given position, applying forces from all active gravity sources.
        /// </summary>
        /// <param name="position">Position to get gravity for</param>
        /// <param name="upAxis">Up axis (normalized negative gravity) at the position</param>
        /// <returns>Gravity at the position.</returns>
        public static Vector3 GetGravity(Vector3 position, out Vector3 upAxis)
        {
            // If no sources are defined, use default gravity
            if (IsDefaultGravity)
            {
                Vector3 defaultGravity = DefaultGravity();
                upAxis = -defaultGravity;
                return defaultGravity;
            }

            Vector3 gravity = Vector3.zero;
            for (int i = 0; i < sources.Count; i++)
            {
                gravity += sources[i].GetGravity(position);
            }
            upAxis = -gravity.normalized;
            return gravity;
        }

        /// <summary>
        /// Get the up axis at the given position, based on the negative gravity at the position.
        /// </summary>
        /// <param name="position">Position to get up axis for</param>
        /// <returns>Up axis vector at the position.</returns>
        public static Vector3 GetUpAxis(Vector3 position)
        {
            // If no sources are defined, use default gravity
            if (IsDefaultGravity)
            {
                return -DefaultGravity();
            }

            Vector3 gravity = Vector3.zero;
            for (int i = 0; i < sources.Count; i++)
            {
                gravity += sources[i].GetGravity(position);
            }
            return -gravity.normalized;
        }

        /// <summary>
        /// Gets the default gravity (no custom sources)
        /// </summary>
        /// <returns>Default gravity</returns>
        public static Vector3 DefaultGravity()
        {
            return Physics.gravity;
        }
    }
}
