using System;
using System.Collections.Generic;
using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// Procedural placeholder art in a "cartoon horror" style: flat fills, thick dark outlines,
    /// big eyes. Every sprite is generated at startup so the prototype needs no imported assets.
    /// Swap these out for real sprites later by assigning SpriteRenderer.sprite elsewhere.
    /// </summary>
    public static class Art
    {
        public static readonly Color Ink = new Color(0.07f, 0.05f, 0.09f);

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Pixel => Get("pixel", () => Build(4, 4, (x, y) => Color.white));

        public static Sprite Player => Get("player", () => Shape(64, (x, y) =>
        {
            float d = Circle(x, y, 0f, -0.05f, 0.78f);
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            // hair cap (bowl cut)
            if (y > 0.12f - 0.25f * Mathf.Abs(x) * Mathf.Abs(x) && y > -0.1f) return new Color(0.12f, 0.1f, 0.16f);
            if (Circle(x, y, -0.27f, -0.12f, 0.11f) < 0 || Circle(x, y, 0.27f, -0.12f, 0.11f) < 0) return Ink;
            if (Circle(x, y, -0.45f, -0.35f, 0.1f) < 0 || Circle(x, y, 0.45f, -0.35f, 0.1f) < 0) return new Color(1f, 0.6f, 0.6f);
            return new Color(1f, 0.89f, 0.76f);
        }));

        // 부적 (talisman) projectile: yellow paper with red seal stroke
        public static Sprite Talisman => Get("talisman", () => Shape(32, (x, y) =>
        {
            float ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            if (ax > 0.55f || ay > 0.9f) return Clear;
            if (ax > 0.42f || ay > 0.78f) return Ink;
            if (ax < 0.12f && ay < 0.6f) return new Color(0.85f, 0.1f, 0.12f);
            if (ay < 0.1f && ax < 0.3f) return new Color(0.85f, 0.1f, 0.12f);
            return new Color(1f, 0.88f, 0.35f);
        }));

        public static Sprite Bullet => Get("bullet", () => Shape(32, (x, y) =>
        {
            float d = Circle(x, y, 0, 0, 0.7f);
            if (d > 0.15f) return Clear;
            if (d > 0f) return Ink;
            return Circle(x, y, -0.2f, 0.2f, 0.2f) < 0 ? new Color(1f, 0.7f, 0.75f) : new Color(0.85f, 0.1f, 0.25f);
        }));

        // 도깨비불 (goblin fire wisp)
        public static Sprite Wisp => Get("wisp", () => Shape(64, (x, y) =>
        {
            float flame = Circle(x, y, 0, -0.25f, 0.6f);
            float tip = Mathf.Abs(x) - (0.75f - y) * 0.55f; // cone toward top
            float body = (y > -0.25f) ? Mathf.Max(tip, -0.9f - y) : flame;
            body = Mathf.Min(body, flame);
            if (y > 0.85f) body = 1;
            if (body > 0.09f) return Clear;
            if (body > 0f) return Ink;
            if (Circle(x, y, -0.2f, -0.2f, 0.12f) < 0 || Circle(x, y, 0.2f, -0.2f, 0.12f) < 0) return Color.white;
            return y < 0.1f ? new Color(0.45f, 0.85f, 1f) : new Color(0.25f, 0.55f, 1f);
        }));

        // 물귀신 (drowned ghost): grey-green blob hidden behind wet hair, one eye showing
        public static Sprite Mulgwisin => Get("mul", () => Shape(64, (x, y) =>
        {
            float d = Circle(x, y, 0, -0.1f, 0.8f);
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            bool strand = Mathf.Sin(x * 22f) > 0.1f && x > -0.25f;
            if (Circle(x, y, -0.4f, -0.05f, 0.14f) < 0) return Circle(x, y, -0.4f, -0.05f, 0.06f) < 0 ? Ink : new Color(0.95f, 0.95f, 0.8f);
            if (strand || y > 0.35f) return new Color(0.06f, 0.1f, 0.1f);
            return new Color(0.45f, 0.6f, 0.55f);
        }));

        // 처녀귀신 (maiden ghost): white robe, long black hair, pale face, red mouth
        public static Sprite Cheonyeo => Get("cheonyeo", () => Shape(64, (x, y) =>
        {
            float head = Circle(x, y, 0, 0.35f, 0.42f);
            float robe = Mathf.Max(Mathf.Abs(x) - (0.25f + (0.35f - y) * 0.45f), Mathf.Max(y - 0.2f, -0.95f - y));
            float hair = Mathf.Max(Mathf.Abs(x) - 0.5f, Mathf.Max(y - 0.8f, -0.4f - y));
            float d = Mathf.Min(Mathf.Min(head, robe), hair);
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            if (head < 0 && Mathf.Abs(x) < 0.26f && y < 0.55f)
            {
                if (Circle(x, y, -0.12f, 0.38f, 0.06f) < 0 || Circle(x, y, 0.12f, 0.38f, 0.06f) < 0) return Ink;
                if (Circle(x, y, 0, 0.18f, 0.06f) < 0) return new Color(0.8f, 0.05f, 0.1f);
                return new Color(0.88f, 0.9f, 0.95f);
            }
            if (hair < 0 && (head < 0 || Mathf.Abs(x) > 0.3f)) return new Color(0.05f, 0.04f, 0.08f);
            return new Color(0.93f, 0.93f, 0.97f);
        }));

        // 달걀귀신 (egg ghost): a faceless egg. That's the horror.
        public static Sprite Dalgyal => Get("dalgyal", () => Shape(64, (x, y) =>
        {
            float ey = y > 0 ? y / 0.95f : y / 0.75f;
            float d = Mathf.Sqrt(x * x / (0.62f * 0.62f) + ey * ey) - 1f;
            if (d > 0.12f) return Clear;
            if (d > 0f) return Ink;
            if (Circle(x, y, -0.22f, 0.35f, 0.12f) < 0) return Color.white;
            return new Color(0.98f, 0.95f, 0.86f);
        }));

        // 도깨비 대장 (goblin chief) boss
        public static Sprite Dokkaebi => Get("dokkaebi", () => Shape(128, (x, y) =>
        {
            float head = Circle(x, y, 0, -0.1f, 0.72f);
            float hornL = Mathf.Max(Mathf.Abs(x + 0.35f) - (0.95f - y) * 0.35f, 0.55f - y);
            float hornR = Mathf.Max(Mathf.Abs(x - 0.35f) - (0.95f - y) * 0.35f, 0.55f - y);
            float d = Mathf.Min(head, Mathf.Min(hornL, hornR));
            if (d > 0.05f) return Clear;
            if (d > 0f) return Ink;
            if (head > 0) return new Color(0.95f, 0.85f, 0.55f);
            if (Circle(x, y, -0.28f, 0.08f, 0.17f) < 0 || Circle(x, y, 0.28f, 0.08f, 0.17f) < 0)
                return (Circle(x, y, -0.28f, 0.06f, 0.07f) < 0 || Circle(x, y, 0.28f, 0.06f, 0.07f) < 0) ? Ink : new Color(1f, 0.85f, 0.1f);
            if (y < -0.3f && y > -0.55f && Mathf.Abs(x) < 0.42f)
                return (Mathf.Repeat(x * 6f, 1f) < 0.12f || y > -0.34f || y < -0.51f) ? Ink : Color.white;
            return new Color(0.82f, 0.18f, 0.15f);
        }));

        // 장독 (earthenware jar) obstacle
        public static Sprite Jar => Get("jar", () => Shape(64, (x, y) =>
        {
            float body = Mathf.Sqrt(x * x / 0.7f + (y + 0.1f) * (y + 0.1f) / 0.6f) - 1f;
            float lid = Mathf.Max(Mathf.Abs(x) - 0.45f, Mathf.Abs(y - 0.72f) - 0.13f);
            float d = Mathf.Min(body, lid);
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            if (lid < 0) return new Color(0.25f, 0.15f, 0.1f);
            return (y > 0.25f && x < -0.2f) ? new Color(0.62f, 0.38f, 0.22f) : new Color(0.45f, 0.26f, 0.15f);
        }));

        // 혼불 (soul flame) - health
        public static Sprite Soul => Get("soul", () => Shape(32, (x, y) =>
        {
            float d = Mathf.Min(Circle(x, y, 0, -0.2f, 0.6f), Mathf.Max(Mathf.Abs(x) - (0.8f - y) * 0.45f, -0.2f - y));
            if (y > 0.85f) d = 1;
            if (d > 0.12f) return Clear;
            if (d > 0f) return Ink;
            return Circle(x, y, 0, -0.25f, 0.3f) < 0 ? new Color(1f, 0.95f, 0.7f) : new Color(1f, 0.55f, 0.2f);
        }));

        public static Sprite SoulEmpty => Get("soulEmpty", () => Shape(32, (x, y) =>
        {
            float d = Mathf.Min(Circle(x, y, 0, -0.2f, 0.6f), Mathf.Max(Mathf.Abs(x) - (0.8f - y) * 0.45f, -0.2f - y));
            if (y > 0.85f) d = 1;
            if (d > 0.12f) return Clear;
            if (d > 0f) return Ink;
            return new Color(0.2f, 0.18f, 0.25f);
        }));

        public static Sprite Orb => Get("orb", () => Shape(32, (x, y) =>
        {
            float d = Circle(x, y, 0, 0, 0.9f);
            if (d > 0) return Clear;
            float a = Mathf.Clamp01(-d / 0.9f);
            return new Color(1, 1, 1, a * a);
        }));

        public static Sprite Pedestal => Get("pedestal", () => Shape(64, (x, y) =>
        {
            float d = Mathf.Max(Mathf.Abs(x) - 0.8f, Mathf.Abs(y + 0.3f) - 0.45f);
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            return y > 0.05f ? new Color(0.55f, 0.45f, 0.4f) : new Color(0.38f, 0.3f, 0.28f);
        }));

        public static Sprite Portal => Get("portal", () => Shape(64, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 0.95f) return Clear;
            if (r > 0.85f) return Ink;
            float swirl = Mathf.Sin(Mathf.Atan2(y, x) * 3f + r * 12f);
            return swirl > 0 ? new Color(0.35f, 0.1f, 0.5f) : new Color(0.1f, 0.03f, 0.15f);
        }));

        /// <summary>Simple coloured icon for items (circle with a glyph-like mark).</summary>
        public static Sprite ItemIcon(int seed, Color c) => Get("item" + seed, () => Shape(48, (x, y) =>
        {
            float d = Circle(x, y, 0, 0, 0.7f);
            if (d > 0.12f) return Clear;
            if (d > 0f) return Ink;
            float mark = seed % 3 == 0 ? Mathf.Abs(x) - 0.12f : seed % 3 == 1 ? Mathf.Abs(y) - 0.12f : Mathf.Abs(Mathf.Abs(x) - Mathf.Abs(y)) - 0.1f;
            if (mark < 0 && Circle(x, y, 0, 0, 0.45f) < 0) return Ink;
            return Circle(x, y, -0.2f, 0.25f, 0.18f) < 0 ? Color.Lerp(c, Color.white, 0.6f) : c;
        }));

        public static Sprite Floor(int w, int h, Color baseColor, int seed) => Get($"floor{w}x{h}_{seed}_{baseColor}", () =>
        {
            var rng = new System.Random(seed);
            return Build(w * 4, h * 4, (x, y) =>
            {
                // wooden floorboards (마룻바닥) with slight noise
                int board = y / 3;
                float n = (float)rng.NextDouble() * 0.03f;
                bool seam = y % 3 == 0 || ((x + board * 7) % 17 == 0);
                float shade = (board % 2 == 0 ? 0.0f : 0.025f) + n - (seam ? 0.06f : 0f);
                return new Color(baseColor.r + shade, baseColor.g + shade, baseColor.b + shade, 1);
            }, 4);
        });

        // ---------- helpers ----------

        static readonly Color Clear = new Color(0, 0, 0, 0);

        static float Circle(float x, float y, float cx, float cy, float r)
        {
            float dx = x - cx, dy = y - cy;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        /// <summary>그림 교체 슬롯. 씬의 GameManager 에 연결된 ArtSet 을 쓴다.</summary>
        public static ArtSet Overrides => GameManager.I != null ? GameManager.I.artSet : null;

        static Sprite Get(string key, Func<Sprite> make)
        {
            // 1) 인스펙터에서 넣은 그림이 있으면 그것을 쓴다
            if (Overrides != null)
            {
                var custom = Overrides.Find(key);
                if (custom != null) return custom;
            }
            // 2) 없으면 코드로 그린 임시 그림
            if (!cache.TryGetValue(key, out var s) || s == null) { s = make(); cache[key] = s; }
            return s;
        }
        /// <summary>Square sprite of size px, shape function receives coords in [-1,1]. 1 world unit wide.</summary>
        static Sprite Shape(int px, Func<float, float, Color> f)
        {
            return Build(px, px, (ix, iy) => f((ix + 0.5f) / px * 2f - 1f, (iy + 0.5f) / px * 2f - 1f), px, FilterMode.Bilinear);
        }

        static Sprite Build(int w, int h, Func<int, int, Color> f, float ppu = 4, FilterMode filter = FilterMode.Point)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = filter, wrapMode = TextureWrapMode.Clamp };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = f(x, y);
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }
    }
}
