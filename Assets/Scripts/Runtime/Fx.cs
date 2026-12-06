using UnityEngine;

namespace DontOpen
{
    /// <summary>작은 파편 이펙트와 화면 흔들림. 에셋 없이 코드로 만든다.</summary>
    public class Fx : MonoBehaviour
    {
        Vector2 vel;
        float life, maxLife;
        SpriteRenderer sr;
        Color color;

        public static void Burst(Vector2 pos, Color c, int count, float size = 0.2f, float speed = 4f)
        {
            var parent = GameManager.I != null ? GameManager.I.RunRoot : null;
            for (int i = 0; i < count; i++)
            {
                var go = Spawn.Sprite("fx", Art.Orb, pos, parent, 30, size * Random.Range(0.7f, 1.3f));
                var f = go.AddComponent<Fx>();
                f.sr = go.GetComponent<SpriteRenderer>();
                f.color = c;
                f.vel = Random.insideUnitCircle.normalized * speed * Random.Range(0.4f, 1f);
                f.life = f.maxLife = Random.Range(0.25f, 0.5f);
            }
        }

        void Update()
        {
            life -= Time.deltaTime;
            if (life <= 0) { Destroy(gameObject); return; }
            transform.position += (Vector3)(vel * Time.deltaTime);
            vel *= 1f - 5f * Time.deltaTime;
            var c = color; c.a = life / maxLife; sr.color = c;
        }

        public static void Shake(float amount) { if (CameraRig.I != null) CameraRig.I.Shake(amount); }
    }
}
