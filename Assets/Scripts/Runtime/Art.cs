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

        // 야광귀 (night-glow thief imp): small indigo imp, glowing yellow eyes, one horn, grin
        public static Sprite Yagwanggwi => Get("yagwanggwi", () => Shape(64, (x, y) =>
        {
            float body = Circle(x, y, 0, -0.12f, 0.62f);
            float horn = Mathf.Max(Mathf.Abs(x - 0.05f) - (0.85f - y) * 0.28f, 0.4f - y);
            float d = Mathf.Min(body, horn);
            if (y > 0.88f) d = 1;
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            if (body > 0) return new Color(0.95f, 0.8f, 0.3f); // horn
            if (Circle(x, y, -0.22f, 0.02f, 0.15f) < 0 || Circle(x, y, 0.22f, 0.02f, 0.15f) < 0)
                return (Circle(x, y, -0.2f, 0.0f, 0.06f) < 0 || Circle(x, y, 0.24f, 0.0f, 0.06f) < 0) ? Ink : new Color(1f, 0.95f, 0.35f);
            if (y < -0.3f && y > -0.42f && Mathf.Abs(x) < 0.3f + (y + 0.3f)) return new Color(0.95f, 0.95f, 0.9f); // grin
            return (x < -0.2f && y > 0.1f) ? new Color(0.35f, 0.35f, 0.75f) : new Color(0.22f, 0.22f, 0.55f);
        }));

        // 어둑시니 (looming darkness): ragged dark blob with pale slit eyes
        public static Sprite Eodukssini => Get("eodukssini", () => Shape(64, (x, y) =>
        {
            float a = Mathf.Atan2(y, x);
            float rag = 0.72f + 0.08f * Mathf.Sin(a * 7f) + 0.04f * Mathf.Sin(a * 13f + 1f);
            float d = Mathf.Sqrt(x * x + y * y) - rag;
            if (d > 0.08f) return Clear;
            if (d > 0f) return new Color(0.35f, 0.25f, 0.5f, 0.85f); // 흐릿한 가장자리
            bool eye = (Mathf.Abs(y - 0.1f) < 0.05f && Mathf.Abs(Mathf.Abs(x) - 0.25f) < 0.13f);
            if (eye) return new Color(0.9f, 0.85f, 1f);
            float shade = Mathf.Clamp01(1f - Mathf.Sqrt(x * x + y * y) / rag);
            return Color.Lerp(new Color(0.22f, 0.15f, 0.32f), new Color(0.08f, 0.05f, 0.12f), shade);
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

        // 엽전 (brass coin with a square hole)
        public static Sprite Coin => Get("coin", () => Shape(32, (x, y) =>
        {
            float d = Circle(x, y, 0, 0, 0.82f);
            float hole = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) - 0.2f;
            if (d > 0.1f || hole < 0f) return Clear;
            if (d > 0f || hole < 0.1f) return Ink;
            if (Circle(x, y, 0, 0, 0.58f) > 0 && Circle(x, y, 0, 0, 0.58f) < 0.07f) return new Color(0.75f, 0.5f, 0.15f);
            return (x < -0.1f && y > 0.1f) ? new Color(1f, 0.92f, 0.55f) : new Color(0.95f, 0.72f, 0.25f);
        }));

        // 떠돌이 상인의 보따리 (shop marker)
        public static Sprite Bundle => Get("bundle", () => Shape(64, (x, y) =>
        {
            float body = Mathf.Sqrt(x * x / 0.75f + (y + 0.25f) * (y + 0.25f) / 0.42f) - 1f;
            float knotL = Circle(x, y, -0.22f, 0.52f, 0.2f);
            float knotR = Circle(x, y, 0.22f, 0.52f, 0.2f);
            float d = Mathf.Min(body, Mathf.Min(knotL, knotR));
            if (d > 0.08f) return Clear;
            if (d > 0f) return Ink;
            bool dot = Mathf.Repeat(x * 5f + 0.5f, 1f) < 0.25f && Mathf.Repeat(y * 5f, 1f) < 0.25f;
            var cloth = body < 0 ? new Color(0.25f, 0.35f, 0.75f) : new Color(0.3f, 0.42f, 0.85f);
            return dot ? new Color(0.9f, 0.85f, 0.7f) : cloth;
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

        static Sprite Get(string key, Func<Sprite> make)
        {
            if (!cache.TryGetValue(key, out var s) || s == null) { s = make(); cache[key] = s; }
            return s;
        }

        /// <summary>
        /// 해상도 배율. 에디터 도구가 임시 그림을 PNG 로 저장할 때 4 로 올려서 (64px → 256px) 고해상도로 뽑는다.
        /// 그림 크기는 배율과 관계없이 항상 1칸.
        /// </summary>
        public static int Resolution = 1;

        public static void ClearCache() => cache.Clear();

        /// <summary>Square sprite of size px, shape function receives coords in [-1,1]. 1 world unit wide.</summary>
        static Sprite Shape(int px, Func<float, float, Color> f)
        {
            int n = px * Resolution;
            return Build(n, n, (ix, iy) => f((ix + 0.5f) / n * 2f - 1f, (iy + 0.5f) / n * 2f - 1f), n, FilterMode.Bilinear);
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
