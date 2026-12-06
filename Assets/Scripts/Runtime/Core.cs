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
