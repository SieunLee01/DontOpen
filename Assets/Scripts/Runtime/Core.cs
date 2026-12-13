using UnityEngine;

namespace DontOpen
{
    public enum Team { Player, Enemy }

    /// <summary>작은 생성 도우미. 프리팹이 없는 것(이펙트 조각, 벽 블록)만 코드로 만든다.</summary>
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
            return go;
        }

        /// <summary>그림을 지정한 크기(월드 단위)로 늘리거나 줄여서 그린다. 바닥처럼 크기가 정해진 곳에 쓴다.</summary>
        public static void FitTo(SpriteRenderer sr, Vector2 size)
        {
            if (sr.sprite == null) return;
            if ((Vector2)sr.sprite.bounds.size == size) { sr.drawMode = SpriteDrawMode.Simple; return; }
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = size;
        }

        /// <summary>코드로 만드는 점 조명 (문 옆 등불 등).</summary>
        public static UnityEngine.Rendering.Universal.Light2D Light(Transform parent, Color c, float radius, float intensity)
        {
            var go = new GameObject("Light");
            go.transform.SetParent(parent, false);
            var l = go.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            l.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Point;
            l.color = c;
            l.intensity = intensity;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.15f;
            l.falloffIntensity = 0.6f;
            return l;
        }

        /// <summary>
        /// 게임 화면 속 글자 (가격표, "상점" 표시 등). height = 글자 높이(칸).
        /// 부모 크기와 상관없이 같은 크기로 보이고, 어두운 그림자가 함께 그려진다.
        /// </summary>
        public static TextMesh Label(Transform parent, string text, Vector2 localPos, Color color, float height = 0.35f, int order = 40)
        {
            var root = new GameObject("Label").transform;
            root.SetParent(parent, false);
            root.localPosition = localPos;
            var s = parent.lossyScale;
            root.localScale = new Vector3(1f / Mathf.Max(0.01f, s.x), 1f / Mathf.Max(0.01f, s.y), 1f);

            var shadow = MakeText(root, "Shadow", text, Art.Ink, height, order - 1);
            shadow.transform.localPosition = new Vector3(height * 0.08f, -height * 0.08f, 0);
            return MakeText(root, "Text", text, color, height, order);
        }

        static TextMesh MakeText(Transform parent, string name, string text, Color color, float height, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var font = UIFont.Get();
            var tm = go.AddComponent<TextMesh>();
            tm.font = font;
            tm.fontSize = 64;
            tm.characterSize = height / 6.4f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.text = text;
            tm.color = color;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = font.material;
            mr.sortingOrder = order;
            return tm;
        }

        /// <summary>그림자까지 함께 글자를 바꾼다.</summary>
        public static void SetLabel(TextMesh label, string text, Color color)
        {
            if (label == null) return;
            label.text = text;
            label.color = color;
            var shadow = label.transform.parent.Find("Shadow");
            if (shadow != null) shadow.GetComponent<TextMesh>().text = text;
        }

        /// <summary>부적/적 탄 프리팹을 복사해서 발사한다.</summary>
        public static Projectile Shot(Team team, Vector2 pos, Vector2 vel, float damage, float life, Transform parent,
            float size = 0.5f, bool pierce = false, bool homing = false)
        {
            var assets = GameAssets.Current;
            var prefab = team == Team.Player ? assets.talisman : assets.enemyBullet;
            var p = Object.Instantiate(prefab, pos, Quaternion.identity, parent);
            p.transform.localScale = Vector3.one * size;
            p.Init(team, vel, damage, life, pierce, homing);
            return p;
        }
    }
}
