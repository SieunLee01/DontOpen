using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DontOpen
{
    /// <summary>
    /// 금은보화를 노리고 흉가에 숨어든 도적. 부적술로 귀신을 쫓는다.
    /// WASD / 왼쪽 스틱 이동, 방향키 / 오른쪽 스틱 부적 던지기.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public class Player : MonoBehaviour
    {
        // stats (items modify these)
        public int maxHp = 6, hp = 6;
        public float moveSpeed = 5f, damage = 3.5f, fireDelay = 0.38f, shotSpeed = 9f, range = 6.5f, shotSize = 0.45f;
        public int multiShot = 1;
        public bool pierce, homing;
        [Tooltip("테스트용 무적 (디버그 F2)")]
        public bool invincible;
        [Tooltip("가진 엽전 (냥)")]
        public int coins;
        public readonly List<ItemDef> items = new List<ItemDef>();

        Rigidbody2D rb;
        SpriteRenderer sr;
        float cooldown, invuln;
        Vector2 move;
        Vector3 baseScale;

        /// <summary>GameAssets 에 연결된 플레이어 프리팹을 복사해서 배치한다.</summary>
        public static Player Create(Vector2 pos, Transform parent)
        {
            return Instantiate(GameAssets.Current.player, pos, Quaternion.identity, parent);
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale; // 프리팹에서 정한 크기
            hp = maxHp;
        }

        void Update()
        {
            if (GameManager.I.State != GameState.Playing) { move = Vector2.zero; return; }

            var kb = Keyboard.current;
            var pad = Gamepad.current;

            move = Vector2.zero;
            Vector2 aim = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) move.y += 1;
                if (kb.sKey.isPressed) move.y -= 1;
                if (kb.dKey.isPressed) move.x += 1;
                if (kb.aKey.isPressed) move.x -= 1;
                if (kb.upArrowKey.isPressed) aim = Vector2.up;
                else if (kb.downArrowKey.isPressed) aim = Vector2.down;
                if (kb.leftArrowKey.isPressed) aim = Vector2.left;
                else if (kb.rightArrowKey.isPressed) aim = Vector2.right;
            }
            if (pad != null)
            {
                if (pad.leftStick.ReadValue().sqrMagnitude > 0.1f) move = pad.leftStick.ReadValue();
                var r = pad.rightStick.ReadValue();
                if (r.sqrMagnitude > 0.3f) aim = Mathf.Abs(r.x) > Mathf.Abs(r.y) ? new Vector2(Mathf.Sign(r.x), 0) : new Vector2(0, Mathf.Sign(r.y));
            }
            move = Vector2.ClampMagnitude(move, 1f);

            UpdateInteract(kb, pad);

            cooldown -= Time.deltaTime;
            if (aim != Vector2.zero && cooldown <= 0) { Fire(aim); cooldown = fireDelay; }

            if (invuln > 0)
            {
                invuln -= Time.deltaTime;
                sr.enabled = invuln <= 0 || Mathf.Repeat(invuln, 0.15f) > 0.06f;
            }
            else sr.enabled = true;

            // squash & stretch while walking
            float t = move.sqrMagnitude > 0.01f ? Mathf.Sin(Time.time * 18f) * 0.06f : 0f;
            transform.localScale = new Vector3(baseScale.x * (1f + t), baseScale.y * (1f - t), 1);
        }

        void FixedUpdate()
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, move * moveSpeed, 1f - Mathf.Exp(-14f * Time.fixedDeltaTime));
        }

        void Fire(Vector2 dir)
        {
            float spread = 14f;
            for (int i = 0; i < multiShot; i++)
            {
                float angle = (i - (multiShot - 1) / 2f) * spread;
                Vector2 d = Quaternion.Euler(0, 0, angle) * dir;
                // inherit a bit of movement, like the genre does
                Vector2 vel = d * shotSpeed + rb.linearVelocity * 0.3f;
                Spawn.Shot(Team.Player, rb.position + dir * 0.4f, vel, damage, range / shotSpeed, GameManager.I.RunRoot, shotSize, pierce, homing);
            }
        }

        public void TakeDamage(int amount)
        {
            if (invincible || invuln > 0 || hp <= 0 || GameManager.I.State != GameState.Playing) return;
            hp -= amount;
            invuln = 1.0f;
            Fx.Shake(0.35f);
            Fx.Burst(transform.position, new Color(1f, 0.3f, 0.3f), 10, 0.25f);
            GameManager.I.Hud.Refresh();
            if (hp <= 0) { hp = 0; GameManager.I.PlayerDied(); }
        }

        public void Heal(int amount)
        {
            hp = Mathf.Min(maxHp, hp + amount);
            GameManager.I.Hud.Refresh();
        }

        public void GiveItem(ItemDef item)
        {
            items.Add(item);
            item.apply(this);
            hp = Mathf.Min(hp, maxHp);
            GameManager.I.Hud.Banner(item.name, item.desc);
            GameManager.I.Hud.Refresh();
        }

        // ---------- 상호작용 (아이템 받침대, 상점) ----------

        readonly List<Interactable> nearby = new List<Interactable>();
        Interactable focused;

        public void AddNearby(Interactable it) { if (!nearby.Contains(it)) nearby.Add(it); }
        public void RemoveNearby(Interactable it) { nearby.Remove(it); }

        /// <summary>가장 가까운 물건의 안내 창을 띄우고, ENTER / SPACE (패드 A) 로 사용한다.</summary>
        void UpdateInteract(Keyboard kb, Gamepad pad)
        {
            nearby.RemoveAll(x => x == null);
            Interactable best = null;
            float bestD = float.MaxValue;
            foreach (var it in nearby)
            {
                float d = ((Vector2)(it.transform.position - transform.position)).sqrMagnitude;
                if (d < bestD) { bestD = d; best = it; }
            }
            focused = best;
            GameManager.I.Hud.SetPrompt(focused, this);

            bool use = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                    || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            if (use && focused != null)
            {
                var it = focused;
                nearby.Remove(it);
                it.Use(this);
                if (it != null) AddNearby(it); // 사용 못 했으면 (엽전 부족 등) 그대로 남는다
                GameManager.I.Hud.SetPrompt(null, this);
            }
        }

        void OnDisable()
        {
            nearby.Clear();
            var gm = GameManager.I;
            if (gm != null && gm.Hud != null) gm.Hud.SetPrompt(null, this);
        }

        public void AddCoins(int amount)
        {
            coins = Mathf.Max(0, coins + amount);
            GameManager.I.Hud.Refresh();
        }

        public void Knock(Vector2 impulse) { rb.AddForce(impulse, ForceMode2D.Impulse); }
    }
}
