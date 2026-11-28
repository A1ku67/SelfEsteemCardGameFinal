using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Heartbeat pulse.</summary>
    public class Pulse : MonoBehaviour
    {
        public float Amount = 0.05f;  // how much bigger it gets (5%)
        public float Speed = 3f;

        void Update()
        {
            float s = 1 + Mathf.Sin(Time.unscaledTime * Speed) * Amount;
            transform.localScale = new Vector3(s, s, 1);
        }
    }
}
