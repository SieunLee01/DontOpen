#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DontOpen
{
    /// <summary>
    /// 테스트용 치트 키. 에디터 Play 와 Development Build 에서만 컴파일되고, 정식 빌드에는 포함되지 않는다.
    ///   F1 도움말 · F2 무적 · F3 체력 회복 · F4 방 안의 적 처치
    ///   F5 신당으로 이동 · F6 보스방으로 이동 · F8 게임 속도 1배/2배 · 1~9 아이템 획득
    /// </summary>
    public class DebugCheats : MonoBehaviour
    {
        bool showHelp = true, invincible;
        float speed = 1f;

        static readonly Key[] DigitKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
        static readonly Key[] NumpadKeys = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9 };

        void Update()
        {
            var gm = GameManager.I;
            var kb = Keyboard.current;
            if (gm == null || kb == null) return;

            if (kb.f1Key.wasPressedThisFrame) showHelp = !showHelp;
            RefreshHelp(gm);

            var p = gm.Player;
            if (gm.State != GameState.Playing || p == null) return;

            // 무적 상태는 새 판을 시작해도 유지
            p.invincible = invincible;
            // 일시정지 후 돌아오면 Time.timeScale 이 1로 돌아가므로 다시 맞춘다
            if (!Mathf.Approximately(Time.timeScale, speed)) Time.timeScale = speed;

            if (kb.f2Key.wasPressedThisFrame)
            {
                invincible = !invincible;
                p.invincible = invincible;
                gm.Hud.Banner("[디버그] 무적 " + (invincible ? "ON" : "OFF"), "");
            }
            if (kb.f3Key.wasPressedThisFrame)
            {
                p.Heal(p.maxHp);
                gm.Hud.Banner("[디버그] 체력 회복", "");
            }
            if (kb.f4Key.wasPressedThisFrame && gm.Current != null)
            {
                gm.Current.KillAll();
                gm.Hud.Banner("[디버그] 적 처치", "");
            }
            if (kb.f5Key.wasPressedThisFrame) TeleportTo(gm, RoomType.Treasure, "신당");
            if (kb.f6Key.wasPressedThisFrame) TeleportTo(gm, RoomType.Boss, "보스방");
            if (kb.f7Key.wasPressedThisFrame)
            {
                p.AddCoins(50);
                gm.Hud.Banner("[디버그] 엽전 +50냥", "");
            }
            if (kb.f9Key.wasPressedThisFrame)
            {
                if (gm.Stage < Stages.Count) gm.GoToStage(gm.Stage + 1);
                else gm.Hud.Banner("[디버그] 마지막 스테이지입니다", "");
                return;
            }
            if (kb.f8Key.wasPressedThisFrame)
            {
                speed = speed > 1f ? 1f : 2f;
                Time.timeScale = speed;
                gm.Hud.Banner($"[디버그] 게임 속도 {speed:0}배", "");
            }

            for (int i = 0; i < DigitKeys.Length && i < Items.All.Count; i++)
            {
                if (kb[DigitKeys[i]].wasPressedThisFrame || kb[NumpadKeys[i]].wasPressedThisFrame)
                    p.GiveItem(Items.All[i]);
            }
        }

        void TeleportTo(GameManager gm, RoomType type, string label)
        {
            var room = gm.Rooms.Values.FirstOrDefault(r => r.type == type);
            if (room == null) return;
            // 방 가운데(아이템 받침대·보스 위치)를 피해 아래쪽에 내려놓는다
            var rb = gm.Player.GetComponent<Rigidbody2D>();
            rb.position = room.Center + Vector2.down * 2.5f;
            rb.linearVelocity = Vector2.zero;
            gm.Hud.Banner($"[디버그] {label}으로 이동", "");
        }

        void RefreshHelp(GameManager gm)
        {
            if (gm.Hud == null) return;
            if (!showHelp) { gm.Hud.SetDebugText("F1 디버그 도움말"); return; }
            gm.Hud.SetDebugText(
                "[디버그]  F1 도움말 숨기기\n" +
                $"F2 무적 ({(invincible ? "ON" : "OFF")})   F3 체력 회복\n" +
                "F4 방 안의 적 처치\n" +
                "F5 신당으로 이동   F6 보스방으로 이동\n" +
                "F7 엽전 +50냥\n" +
                $"F8 게임 속도 ({speed:0}배)   F9 다음 스테이지\n" +
                "1~9 아이템 획득");
        }
    }
}
#endif
