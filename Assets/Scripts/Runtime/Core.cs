using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DontOpen
{
    public enum Team { Player, Enemy }

    /// <summary>Marks walls, closed doors and obstacles: projectiles break on these.</summary>
    public class Solid : MonoBehaviour { }

    public static class Spawn
    {
        public static GameObject Sprite(string name, Sprite sprite, Vector2 pos, Transform parent, int order = 0, float scale = 1f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            // 어떤 해상도의 그림을 넣어도 긴 변이 1칸(1 unit)이 되도록 맞춘다.
            // 오브젝트 크기(scale)는 그대로라서 충돌 범위·조명은 영향을 받지 않는다.
            if (sprite != null)
            {
                Vector2 b = sprite.bounds.size;
                float longest = Mathf.Max(b.x, b.y);
                if (Mathf.Abs(longest - 1f) > 0.01f) FitTo(sr, b / longest);
            }
            return go;
        }

        /// <summary>그림을 지정한 크기(월드 단위)로 늘리거나 줄여서 그린다.</summary>
        public static void FitTo(SpriteRenderer sr, Vector2 size)
        {
            if (sr.sprite == null) return;
            if ((Vector2)sr.sprite.bounds.size == size) { sr.drawMode = SpriteDrawMode.Simple; return; }
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
        }

        public static Rigidbody2D Body(GameObject go, float damping = 8f)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.linearDamping = damping;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            return rb;
        }

        public static Light2D Light(Transform parent, Color c, float radius, float intensity)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent, false);
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = c;
            l.intensity = intensity;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.15f;
            l.falloffIntensity = 0.6f;
            return l;
        }

        public static Projectile Shot(Team team, Vector2 pos, Vector2 vel, float damage, float life, Transform parent,
            float size = 0.5f, bool pierce = false, bool homing = false)
        {
            var go = Sprite(team == Team.Player ? "Talisman" : "Bullet", team == Team.Player ? Art.Talisman : Art.Bullet, pos, parent, 20, size);
            var p = go.AddComponent<Projectile>();
            p.Init(team, vel, damage, life, pierce, homing);
            return p;
        }
    }

    public class Projectile : MonoBehaviour
    {
        Team team;
        Rigidbody2D rb;
        float damage, life, speed;
        bool pierce, homing;
        readonly HashSet<Enemy> hitSet = new HashSet<Enemy>();

        public void Init(Team t, Vector2 vel, float dmg, float lifetime, bool pierceEnemies, bool home)
        {
            team = t; damage = dmg; life = lifetime; pierce = pierceEnemies; homing = home;
            speed = vel.magnitude;
            rb = Spawn.Body(gameObject, 0);
            rb.linearVelocity = vel;
            var c = gameObject.AddComponent<CircleCollider2D>();
            c.isTrigger = true;
            c.radius = 0.35f;
            Face(vel);
        }

        void Face(Vector2 v)
        {
            if (team == Team.Player) transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - 90f);
        }

        void FixedUpdate()
        {
            life -= Time.fixedDeltaTime;
            if (life <= 0) { Pop(); return; }
            if (homing)
            {
                var target = GameManager.I.NearestEnemy(rb.position, 6f);
                if (target != null)
                {
                    Vector2 want = ((Vector2)target.transform.position - rb.position).normalized * speed;
                    rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, want, 6f * Time.fixedDeltaTime).normalized * speed;
                    Face(rb.linearVelocity);
                }
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Solid>() != null) { Pop(); return; }
            if (team == Team.Player)
            {
                var e = other.GetComponentInParent<Enemy>();
                if (e != null && !hitSet.Contains(e))
                {
                    hitSet.Add(e);
                    e.Hit(damage, rb.linearVelocity.normalized);
                    if (!pierce) Pop();
                }
            }
            else
            {
                var p = other.GetComponent<Player>();
                if (p != null) { p.TakeDamage(1); Pop(); }
            }
        }

        void Pop()
        {
            Fx.Burst(transform.position, team == Team.Player ? new Color(1f, 0.85f, 0.3f) : new Color(0.9f, 0.1f, 0.3f), 4, 0.15f);
            Destroy(gameObject);
        }
    }

    /// <summary>Tiny particle bits, flashes and screen shake. Juice without assets.</summary>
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

    public class CameraRig : MonoBehaviour
    {
        static CameraRig instance;
        public static CameraRig I => instance != null ? instance : (instance = FindAnyObjectByType<CameraRig>());
        public Vector3 target;
        float shake;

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

        Vector2 lastShake;
    }

    /// <summary>Gentle bobbing + optional pulsing, used for pickups and the portal.</summary>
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
