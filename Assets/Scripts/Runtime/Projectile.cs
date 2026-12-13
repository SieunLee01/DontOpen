using System.Collections.Generic;
using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 부적 / 귀신 탄. 프리팹에 Rigidbody2D + 트리거 CircleCollider2D 가 붙어 있어야 한다.
    /// 부적 그림은 위쪽을 향하게 그리면 날아가는 방향으로 자동 회전한다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [Tooltip("날아가는 방향으로 그림을 회전할지 (부적은 켬, 둥근 탄은 끔)")]
        public bool rotateToDirection = true;
        public Color popColor = new Color(1f, 0.85f, 0.3f);

        Team team;
        Rigidbody2D rb;
        float damage, life, speed;
        bool pierce, homing;
        readonly HashSet<Enemy> hitSet = new HashSet<Enemy>();

        public void Init(Team t, Vector2 vel, float dmg, float lifetime, bool pierceEnemies, bool home)
        {
            team = t; damage = dmg; life = lifetime; pierce = pierceEnemies; homing = home;
            speed = vel.magnitude;
            rb = GetComponent<Rigidbody2D>();
            rb.linearVelocity = vel;
            Face(vel);
        }

        void Face(Vector2 v)
        {
            if (rotateToDirection) transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg - 90f);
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
            var jar = other.GetComponent<Jar>();
            if (jar != null) { if (team == Team.Player) jar.Hit(); Pop(); return; }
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
            Fx.Burst(transform.position, popColor, 4, 0.15f);
            Destroy(gameObject);
        }
    }
}
