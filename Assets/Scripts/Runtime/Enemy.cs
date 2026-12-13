using UnityEngine;

namespace DontOpen
{
    public enum EnemyKind { Wisp, Mulgwisin, Cheonyeo, Dalgyal, Boss, Yagwanggwi, Eodukssini }

    /// <summary>
    /// 모든 귀신의 공통 부분: 체력, 등장 연출, 피격, 접촉 피해.
    /// 프리팹에 SpriteRenderer · Rigidbody2D · CircleCollider2D 와 함께 붙어 있다.
    /// 그림 색(SpriteRenderer Color)과 체력(Max Hp)은 프리팹에서 바로 바꿀 수 있다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public abstract class Enemy : MonoBehaviour
    {
        [Tooltip("최대 체력. 부적 기본 공격력은 3.5")]
        public float maxHp = 10;
        [HideInInspector] public float hp;
        [HideInInspector] public Room room;

        protected Rigidbody2D rb;
        protected SpriteRenderer sr;
        protected float spawnTimer = 0.7f, flash, timer;
        protected Color tint = Color.white;
        protected Player P => GameManager.I.Player;
        protected Vector2 ToPlayer => P != null ? ((Vector2)P.transform.position - rb.position) : Vector2.zero;
        protected bool Active => spawnTimer <= 0 && GameManager.I.State == GameState.Playing;

        /// <summary>GameAssets 에 연결된 프리팹을 복사해서 방에 배치한다.</summary>
        public static Enemy Create(EnemyKind kind, Vector2 pos, Room room)
        {
            var prefab = GameAssets.Current.EnemyPrefab(kind);
            var e = Instantiate(prefab, pos, Quaternion.identity, room.transform);
            e.room = room;
            // 스테이지가 올라갈수록 단단해진다
            var stage = GameManager.I.StageDef;
            e.maxHp *= kind == EnemyKind.Boss ? stage.bossHp : stage.enemyHp;
            e.hp = e.maxHp;
            return e;
        }

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            tint = sr.color;
            hp = maxHp;
        }

        protected virtual void Start() { }

        protected virtual void Update()
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
                var c = tint; c.a = tint.a * (1f - spawnTimer / 0.7f); sr.color = c;
                return;
            }
            flash -= Time.deltaTime;
            sr.color = flash > 0 ? new Color(1f, 0.45f, 0.45f, tint.a) : tint;
        }

        void FixedUpdate()
        {
            if (!Active) { rb.linearVelocity = Vector2.zero; return; }
            Tick(Time.fixedDeltaTime);
        }

        protected abstract void Tick(float dt);

        public virtual void Hit(float dmg, Vector2 dir)
        {
            if (spawnTimer > 0) return;
            hp -= dmg;
            flash = 0.08f;
            rb.AddForce(dir * 3f * rb.mass, ForceMode2D.Impulse);
            if (hp <= 0) Die();
        }

        /// <summary>즉시 처치 (디버그용). 등장 연출 중이어도 바로 죽는다.</summary>
        public void ForceKill() { if (this != null && hp > 0) { hp = 0; Die(); } }

        protected virtual void Die()
        {
            Fx.Burst(transform.position, new Color(0.7f, 0.8f, 1f), 14, 0.3f, 5f);
            Fx.Shake(0.12f);
            room.OnEnemyDied(this);
            Destroy(gameObject);
        }

        void OnCollisionStay2D(Collision2D c)
        {
            if (!Active) return;
            var p = c.collider.GetComponent<Player>();
            if (p != null) OnTouchPlayer(p);
        }

        /// <summary>플레이어와 닿아 있을 때 (기본: 혼불 1칸 피해).</summary>
        protected virtual void OnTouchPlayer(Player p) => p.TakeDamage(1);

        /// <summary>처치되지 않고 사라진다 (보상 없음). 방에서는 처치된 것으로 친다.</summary>
        protected void Vanish(Color c)
        {
            if (hp <= 0) return;
            hp = 0;
            Fx.Burst(transform.position, c, 18, 0.3f, 4f);
            room.OnEnemyDied(this);
            Destroy(gameObject);
        }

        protected void Shoot(Vector2 dir, float speed = 5f, float life = 3f)
        {
            Spawn.Shot(Team.Enemy, rb.position + dir.normalized * 0.5f, dir.normalized * speed, 1, life, GameManager.I.RunRoot, 0.4f);
        }

        protected void Ring(int count, float speed, float offsetDeg = 0)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (offsetDeg + 360f * i / count) * Mathf.Deg2Rad;
                Shoot(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), speed, 4f);
            }
        }
    }
}
