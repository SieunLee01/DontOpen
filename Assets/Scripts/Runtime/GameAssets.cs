using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 게임이 생성하는 프리팹과 그림 목록 (Assets/Prefabs/GameAssets).
    /// 코드는 여기 연결된 프리팹을 복사(Instantiate)해서 배치만 한다.
    /// 그림·크기·충돌 범위·조명은 각 프리팹을 더블클릭해서 직접 수정하면 된다.
    /// </summary>
    [CreateAssetMenu(menuName = "Do Not Open/Game Assets", fileName = "GameAssets")]
    public class GameAssets : ScriptableObject
    {
        public static GameAssets Current => GameManager.I != null ? GameManager.I.assets : null;

        [Header("플레이어")]
        public Player player;
        public Projectile talisman;

        [Header("귀신")]
        public Enemy wisp;
        public Enemy mulgwisin;
        public Enemy cheonyeo;
        public Enemy dalgyal;
        public Enemy dokkaebiBoss;
        [Tooltip("야광귀 (2막부터, 엽전 도둑)")]
        public Enemy yagwanggwi;
        [Tooltip("어둑시니 (2막부터, 내버려 두면 커짐)")]
        public Enemy eodukssini;
        public Projectile enemyBullet;

        [Header("방 / 오브젝트")]
        public GameObject jar;
        public ItemPickup itemPickup;
        public HealPickup healPickup;
        public ExitPortal exitPortal;
        [Tooltip("항아리에서 나오는 엽전")]
        public CoinPickup coinPickup;
        [Tooltip("보스방의 떠돌이 상인 보따리 (가격·진열 수는 프리팹에서)")]
        public ShopSign shopSign;
        [Tooltip("방 바닥 그림. 어떤 크기든 방(15x9칸)에 꽉 차게 늘어난다.")]
        public Sprite floor;
        [Tooltip("스테이지별 바닥 그림 (0 사랑채, 1 안채, 2 사당). 비어 있으면 위 Floor 그림에 스테이지 색을 입혀 씀")]
        public Sprite[] stageFloors = new Sprite[3];

        [Header("UI")]
        [Tooltip("타이틀 화면 프리팹 (Assets/Prefabs/UI/TitleScreen)")]
        public TitleScreen titleScreen;
        public Sprite soul;
        public Sprite soulEmpty;
        [Tooltip("화면 왼쪽 위 엽전 아이콘")]
        public Sprite coin;

        [Header("아이템 아이콘 (순서 = Items.cs 목록 순서)")]
        [Tooltip("0 팥 주머니, 1 엽전 꾸러미, 2 복숭아 나뭇가지, 3 짚신, 4 무당 방울, 5 굵은 소금, 6 청동 거울, 7 삼신 실타래, 8 호랑이 발톱")]
        public Sprite[] itemIcons = new Sprite[9];

        public Enemy EnemyPrefab(EnemyKind kind) => kind switch
        {
            EnemyKind.Wisp => wisp,
            EnemyKind.Mulgwisin => mulgwisin,
            EnemyKind.Cheonyeo => cheonyeo,
            EnemyKind.Dalgyal => dalgyal,
            EnemyKind.Yagwanggwi => yagwanggwi,
            EnemyKind.Eodukssini => eodukssini,
            _ => dokkaebiBoss
        };

        /// <summary>스테이지(1부터) 전용 바닥 그림. 없으면 null.</summary>
        public Sprite StageFloor(int stage) => stageFloors != null && stage >= 1 && stage <= stageFloors.Length ? stageFloors[stage - 1] : null;

        public Sprite ItemIcon(int id) => itemIcons != null && id >= 0 && id < itemIcons.Length ? itemIcons[id] : null;
    }
}
