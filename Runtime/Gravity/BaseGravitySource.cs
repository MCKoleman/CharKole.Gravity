using UnityEngine;
using CharKole.Logging;

namespace CharKole.Gravity
{
    /// <summary>
    /// Base gravity source, exposes a GetGravity(position) function for calculating local gravity at a position. 
    /// Registers itself with the GravitySystem.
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
    public abstract class BaseGravitySource : LoggableMonoBehaviour
    {
        public abstract Vector3 GetGravity(Vector3 position);

        protected void OnEnable()
        {
            GravitySystem.Register(this);
        }

        protected void OnDisable()
        {
            GravitySystem.Unregister(this);
        }
    }
}
