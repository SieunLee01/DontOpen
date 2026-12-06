using UnityEngine;

namespace DontOpen
{
    /// <summary>현재 방으로 부드럽게 이동하는 카메라 + 화면 흔들림.</summary>
    public class CameraRig : MonoBehaviour
    {
        static CameraRig instance;
        public static CameraRig I => instance != null ? instance : (instance = FindAnyObjectByType<CameraRig>());
        public Vector3 target;
        float shake;
        Vector2 lastShake;

        void Awake() { instance = this; target = transform.position; }

        public void Shake(float amount) { shake = Mathf.Max(shake, amount); }

        public void Snap(Vector2 pos) { target = new Vector3(pos.x, pos.y, -10); transform.position = target; }

        void LateUpdate()
        {
            var p = Vector3.Lerp(transform.position - (Vector3)lastShake, target, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
            lastShake = Random.insideUnitCircle * shake;
            shake = Mathf.MoveTowards(shake, 0, 1.5f * Time.unscaledDeltaTime);
            transform.position = p + (Vector3)lastShake;
        }
    }
}
