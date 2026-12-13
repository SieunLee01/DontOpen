using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DontOpen
{
    /// <summary>uGUI HUD built in code: soul-flame health, stats, minimap, item banner, boss bar, menus.</summary>
    public class Hud : MonoBehaviour
    {
        Font font;
        RectTransform canvas, hearts, map;
        Text stats, bannerTitle, bannerDesc, panelTitle, panelBody;
        GameObject panel, bossBar;
        Image bossFill, coinIcon, promptIcon;
        Text coinText, stageText, promptTitle, promptDesc, promptAction;
        GameObject prompt;
        CanvasGroup banner;
        float bannerTime;
        readonly List<Image> heartImgs = new List<Image>();
        readonly Dictionary<Vector2Int, Image> mapCells = new Dictionary<Vector2Int, Image>();

        static readonly Color Paper = new Color(0.96f, 0.9f, 0.78f);

        void Awake()
        {
            font = UIFont.Get();

            var c = gameObject.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvas = (RectTransform)transform;

            hearts = Rect("Hearts", canvas, new Vector2(0, 1), new Vector2(40, -40), new Vector2(600, 60), new Vector2(0, 1));
            var hl = hearts.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 6; hl.childControlWidth = hl.childControlHeight = false; hl.childForceExpandWidth = false;

            // 엽전
            coinIcon = Rect("CoinIcon", canvas, new Vector2(0, 1), new Vector2(44, -108), new Vector2(40, 40), new Vector2(0, 1)).gameObject.AddComponent<Image>();
            coinIcon.preserveAspect = true;
            coinText = Label("Coins", canvas, 32, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(94, -108), new Vector2(300, 40));
            coinText.rectTransform.pivot = new Vector2(0, 1);
            coinText.color = new Color(1f, 0.85f, 0.4f);
            Outline(coinText);

            stats = Label("Stats", canvas, 24, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(40, -165), new Vector2(500, 200));
            stats.color = new Color(Paper.r, Paper.g, Paper.b, 0.75f);

            map = Rect("Map", canvas, new Vector2(1, 1), new Vector2(-40, -40), new Vector2(260, 200), new Vector2(1, 1));
            var mapBg = map.gameObject.AddComponent<Image>();
            mapBg.color = new Color(0, 0, 0, 0.45f);
            stageText = Label("Stage", canvas, 28, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-40, -250), new Vector2(400, 40));
            stageText.color = Paper;
            Outline(stageText);

            // banner (item names, room events)
            var b = Rect("Banner", canvas, new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(1000, 140), new Vector2(0.5f, 1));
            banner = b.gameObject.AddComponent<CanvasGroup>();
            banner.alpha = 0;
            bannerTitle = Label("Title", b, 56, TextAnchor.UpperCenter, new Vector2(0.5f, 1), Vector2.zero, new Vector2(1000, 70));
            bannerTitle.color = Paper;
            Outline(bannerTitle);
            bannerDesc = Label("Desc", b, 26, TextAnchor.UpperCenter, new Vector2(0.5f, 1), new Vector2(0, -72), new Vector2(1000, 40));
            bannerDesc.color = new Color(0.85f, 0.8f, 0.7f);
            Outline(bannerDesc);

            // boss bar
            var bb = Rect("BossBar", canvas, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(800, 26), new Vector2(0.5f, 0));
            bb.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.05f, 0.09f);
            var fill = Rect("Fill", bb, new Vector2(0, 0.5f), new Vector2(4, 0), new Vector2(792, 18), new Vector2(0, 0.5f));
            bossFill = fill.gameObject.AddComponent<Image>();
            bossFill.color = new Color(0.8f, 0.15f, 0.12f);
            bossFill.type = Image.Type.Filled;
            bossFill.fillMethod = Image.FillMethod.Horizontal;
            bossFill.sprite = Art.Pixel;
            var bossName = Label("Name", bb, 26, TextAnchor.LowerCenter, new Vector2(0.5f, 1), new Vector2(0, 36), new Vector2(800, 36));
            bossName.text = "도깨비 대장";
            bossName.color = Paper;
            Outline(bossName);
            bossBar = bb.gameObject;
            bossBar.SetActive(false);

            // 상호작용 안내 창 (아이템·상점 앞에 섰을 때)
            var pr = Rect("Prompt", canvas, new Vector2(0.5f, 0), new Vector2(0, 130), new Vector2(820, 150), new Vector2(0.5f, 0));
            pr.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.03f, 0.07f, 0.82f);
            var prOutline = pr.gameObject.AddComponent<Outline>();
            prOutline.effectColor = new Color(1f, 0.85f, 0.4f, 0.6f);
            prOutline.effectDistance = new Vector2(2, -2);
            promptIcon = Rect("Icon", pr, new Vector2(0, 0.5f), new Vector2(24, 0), new Vector2(104, 104), new Vector2(0, 0.5f)).gameObject.AddComponent<Image>();
            promptIcon.preserveAspect = true;
            promptTitle = Label("Title", pr, 38, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(150, -14), new Vector2(640, 46));
            promptTitle.color = Paper;
            Outline(promptTitle);
            promptDesc = Label("Desc", pr, 24, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(150, -62), new Vector2(640, 34));
            promptDesc.color = new Color(0.85f, 0.8f, 0.7f);
            promptAction = Label("Action", pr, 26, TextAnchor.LowerLeft, new Vector2(0, 0), new Vector2(150, 14), new Vector2(640, 34));
            prompt = pr.gameObject;
            prompt.SetActive(false);

            // full-screen panel (title / pause / death / win)
            var p = Rect("Panel", canvas, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            p.anchorMin = Vector2.zero; p.anchorMax = Vector2.one; p.sizeDelta = Vector2.zero;
            p.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.01f, 0.03f, 0.82f);
            panelTitle = Label("Title", p, 96, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(1600, 140));
            panelTitle.color = new Color(0.95f, 0.3f, 0.25f);
            Outline(panelTitle);
            panelBody = Label("Body", p, 34, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1400, 400));
            panelBody.color = Paper;
            panel = p.gameObject;
        }

        void Update()
        {
            if (bannerTime > 0)
            {
                bannerTime -= Time.unscaledDeltaTime;
                banner.alpha = Mathf.Clamp01(bannerTime / 0.6f);
            }
            if (panel.activeSelf && GameManager.I.State == GameState.Title)
                panelTitle.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 2f) * 0.02f);
        }

        public void Refresh()
        {
            var p = GameManager.I.Player;
            if (p == null) return;
            while (heartImgs.Count < p.maxHp)
            {
                var img = Rect("Soul", hearts, Vector2.zero, Vector2.zero, new Vector2(44, 52), Vector2.zero).gameObject.AddComponent<Image>();
                img.preserveAspect = true; // 직접 그린 아이콘 비율 유지
                heartImgs.Add(img);
            }
            for (int i = 0; i < heartImgs.Count; i++)
            {
                heartImgs[i].gameObject.SetActive(i < p.maxHp);
                var a = GameAssets.Current;
                var full = a != null && a.soul != null ? a.soul : Art.Soul;
                var empty = a != null && a.soulEmpty != null ? a.soulEmpty : Art.SoulEmpty;
                heartImgs[i].sprite = i < p.hp ? full : empty;
            }
            var assets = GameAssets.Current;
            coinIcon.sprite = assets != null && assets.coin != null ? assets.coin : Art.Coin;
            coinText.text = $"{p.coins}냥";
            var gmNow = GameManager.I;
            stageText.text = $"제{gmNow.Stage}막 {gmNow.StageDef.name}  ({gmNow.Stage}/{Stages.Count})";
            stats.text = $"공격 {p.damage:0.0}   연사 {1f / p.fireDelay:0.0}/s\n사거리 {p.range:0.0}   속도 {p.moveSpeed:0.0}\n" +
                         (p.items.Count > 0 ? "부적함: " + string.Join(", ", p.items.ConvertAll(x => x.name)) : "");
        }

        public void RefreshMap()
        {
            var gm = GameManager.I;
            if (gm.Rooms == null) return;
            const float cw = 26, ch = 18, gap = 4;
            var origin = gm.Current != null ? gm.Current.cell : Vector2Int.zero;

            foreach (var kv in gm.Rooms)
            {
                var room = kv.Value;
                bool known = room.visited;
                if (!known)
                    foreach (var d in Room.Dirs)
                        if (gm.Rooms.TryGetValue(room.cell + d, out var n) && n.visited) known = true;

                if (!mapCells.TryGetValue(kv.Key, out var img) || img == null)
                {
                    img = Rect("Cell", map, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(cw, ch), new Vector2(0.5f, 0.5f)).gameObject.AddComponent<Image>();
                    mapCells[kv.Key] = img;
                }
                var off = kv.Key - origin;
                img.rectTransform.anchoredPosition = new Vector2(off.x * (cw + gap), off.y * (ch + gap));
                img.gameObject.SetActive(known && Mathf.Abs(off.x) <= 4 && Mathf.Abs(off.y) <= 4);

                Color col = room == gm.Current ? Paper
                          : room.visited ? new Color(0.5f, 0.45f, 0.5f)
                          : new Color(0.25f, 0.22f, 0.28f);
                if (room.type == RoomType.Boss) col = Color.Lerp(col, new Color(0.9f, 0.15f, 0.1f), 0.7f);
                if (room.type == RoomType.Treasure) col = Color.Lerp(col, new Color(1f, 0.8f, 0.2f), 0.7f);
                img.color = col;
            }
        }

        public void ClearMap()
        {
            foreach (var img in mapCells.Values) if (img != null) Destroy(img.gameObject);
            mapCells.Clear();
        }

        Text debugText;

        /// <summary>왼쪽 아래 디버그 안내 문구. null 이면 숨김.</summary>
        public void SetDebugText(string text)
        {
            if (debugText == null)
            {
                debugText = Label("Debug", canvas, 22, TextAnchor.LowerLeft, new Vector2(0, 0), new Vector2(30, 30), new Vector2(700, 400));
                debugText.color = new Color(0.6f, 1f, 0.7f);
                Outline(debugText);
            }
            debugText.gameObject.SetActive(!string.IsNullOrEmpty(text));
            debugText.text = text;
        }

        static readonly Color ActionOk = new Color(1f, 0.85f, 0.4f);
        static readonly Color ActionNo = new Color(0.95f, 0.45f, 0.4f);

        /// <summary>화면 아래 상호작용 안내 창. null 이면 숨김.</summary>
        public void SetPrompt(Interactable it, Player p)
        {
            if (prompt == null) return;
            bool show = it != null && p != null;
            if (prompt.activeSelf != show) prompt.SetActive(show);
            if (!show) return;
            var icon = it.PromptIcon;
            promptIcon.gameObject.SetActive(icon != null);
            promptIcon.sprite = icon;
            promptTitle.text = it.PromptTitle;
            promptDesc.text = it.PromptDesc;
            promptAction.text = it.PromptAction(p);
            promptAction.color = it.CanUse(p) ? ActionOk : ActionNo;
        }

        public void Banner(string title, string desc)
        {
            bannerTitle.text = title;
            bannerDesc.text = desc;
            bannerTime = 3.2f;
            banner.alpha = 1;
        }

        public void SetBoss(DokkaebiBoss boss)
        {
            bossBar.SetActive(boss != null);
            if (boss != null) bossFill.fillAmount = Mathf.Clamp01(boss.hp / boss.maxHp);
        }

        public void ShowPanel(string title, string body, bool big = false)
        {
            panel.SetActive(title != null);
            if (title == null) return;
            panelTitle.text = title;
            panelTitle.fontSize = big ? 110 : 90;
            panelBody.text = body;
        }

        // ---------- builders ----------

        RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2 pivot)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        Text Label(string name, Transform parent, int size, TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 box)
        {
            var rt = Rect(name, parent, anchor, pos, box, new Vector2(anchor.x, anchor.y));
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        static void Outline(Text t)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.07f, 0.05f, 0.09f);
            o.effectDistance = new Vector2(3, -3);
        }
    }
}
