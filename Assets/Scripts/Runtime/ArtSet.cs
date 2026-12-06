using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 그림 교체용 슬롯 모음. Assets/Art/ArtSet.asset 을 선택하면 인스펙터에 칸이 보인다.
    /// 칸에 스프라이트를 끌어다 놓으면 그 그림이 쓰이고, 비워두면 코드로 그린 임시 그림이 나온다.
    /// 크기는 자동으로 맞춰지므로 그림 해상도는 자유롭게 정해도 된다.
    /// </summary>
    [CreateAssetMenu(menuName = "Do Not Open/Art Set", fileName = "ArtSet")]
    public class ArtSet : ScriptableObject
    {
        [Header("플레이어")]
        [Tooltip("귀신 쫓는 아이. 정면을 보는 그림.")]
        public Sprite player;
        [Tooltip("부적 탄환. 위쪽을 향하도록 세로로 그리면 날아가는 방향으로 자동 회전한다.")]
        public Sprite talisman;

        [Header("귀신")]
        public Sprite wisp;          // 도깨비불
        public Sprite mulgwisin;     // 물귀신
        public Sprite cheonyeo;      // 처녀귀신
        public Sprite dalgyal;       // 달걀귀신
        [Tooltip("보스 도깨비 대장")]
        public Sprite dokkaebi;
        [Tooltip("귀신이 쏘는 탄")]
        public Sprite enemyBullet;

        [Header("방 / 오브젝트")]
        [Tooltip("방 바닥. 가로:세로 = 15:9 비율로 그리면 딱 맞는다.")]
        public Sprite floor;
        public Sprite jar;           // 장독 장애물
        public Sprite pedestal;      // 아이템 받침대
        public Sprite portal;        // 저승 문 (출구)

        [Header("UI / 픽업")]
        [Tooltip("체력 칸 (가득 참) · 회복 아이템으로도 쓰인다")]
        public Sprite soul;
        [Tooltip("체력 칸 (비어 있음)")]
        public Sprite soulEmpty;

        [Header("아이템 아이콘 (순서 = Items.cs 목록 순서)")]
        [Tooltip("0 팥 주머니, 1 엽전 꾸러미, 2 복숭아 나뭇가지, 3 짚신, 4 무당 방울, 5 굵은 소금, 6 청동 거울, 7 삼신 실타래, 8 호랑이 발톱")]
        public Sprite[] itemIcons = new Sprite[9];

        /// <summary>Art.cs 의 키 이름으로 슬롯을 찾는다. 비어 있으면 null.</summary>
        public Sprite Find(string key)
        {
            Sprite s = key switch
            {
                "player" => player,
                "talisman" => talisman,
                "wisp" => wisp,
                "mul" => mulgwisin,
                "cheonyeo" => cheonyeo,
                "dalgyal" => dalgyal,
                "dokkaebi" => dokkaebi,
                "bullet" => enemyBullet,
                "jar" => jar,
                "pedestal" => pedestal,
                "portal" => portal,
                "soul" => soul,
                "soulEmpty" => soulEmpty,
                _ => null
            };
            if (s == null && key.StartsWith("floor")) s = floor;
            if (s == null && key.StartsWith("item") && int.TryParse(key.Substring(4), out int id)
                && itemIcons != null && id >= 0 && id < itemIcons.Length) s = itemIcons[id];
            return s != null ? s : null;
        }
    }
}
