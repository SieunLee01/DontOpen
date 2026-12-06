using UnityEngine;

namespace DontOpen
{
    /// <summary>둥둥 떠 있는 움직임 + 회전. 아이템·혼불·출구에 쓴다.</summary>
    public class Bob : MonoBehaviour
    {
        public float amp = 0.1f, speed = 3f, spin;
        Vector3 basePos;
        void Start() { basePos = transform.localPosition; }
        void Update()
        {
            transform.localPosition = basePos + Vector3.up * Mathf.Sin(Time.time * speed) * amp;
            if (spin != 0) transform.Rotate(0, 0, spin * Time.deltaTime);
        }
    }
}
