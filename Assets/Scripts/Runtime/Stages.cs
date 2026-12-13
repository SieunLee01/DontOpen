using UnityEngine;

namespace DontOpen
{
    /// <summary>스테이지 하나의 설정. 숫자를 바꾸면 난이도가 바뀐다.</summary>
    public class StageDef
    {
        public string name, desc;
        public int minRooms, maxRooms;
        /// <summary>방마다 추가로 나오는 귀신 수</summary>
        public int extraEnemies;
        /// <summary>귀신 체력 배율</summary>
        public float enemyHp = 1f;
        /// <summary>보스 체력 배율</summary>
        public float bossHp = 1f;
        /// <summary>강한 귀신(처녀귀신·달걀귀신)이 나오기 쉬운 정도 (방 깊이에 더해짐)</summary>
        public int toughness;
        /// <summary>바닥 색 (GameAssets 의 Stage Floors 칸이 비어 있을 때 Floor 그림에 입힘)</summary>
        public Color floorTint = Color.white;
    }

    /// <summary>3개 스테이지: 사랑채 → 안채 → 사당.</summary>
    public static class Stages
    {
        public static readonly StageDef[] All =
        {
            new StageDef { name = "사랑채", desc = "바깥주인이 머물던 곳. 아직은 조용하다",
                minRooms = 7, maxRooms = 9, extraEnemies = 0, enemyHp = 1f, bossHp = 1f, toughness = 0,
                floorTint = Color.white },
            new StageDef { name = "안채", desc = "깊숙한 안방에 귀한 패물이 숨겨져 있다",
                minRooms = 9, maxRooms = 11, extraEnemies = 1, enemyHp = 1.35f, bossHp = 1.4f, toughness = 2,
                floorTint = new Color(0.78f, 0.85f, 1.05f) },
            new StageDef { name = "사당", desc = "조상의 혼이 잠든 곳. 가장 값진 보물이 있다",
                minRooms = 11, maxRooms = 13, extraEnemies = 2, enemyHp = 1.75f, bossHp = 1.85f, toughness = 4,
                floorTint = new Color(0.95f, 0.75f, 0.9f) },
        };

        public static int Count => All.Length;
    }
}
