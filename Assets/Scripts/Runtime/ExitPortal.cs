using UnityEngine;

namespace DontOpen
{
    /// <summary>저승 문: 보스를 쓰러뜨리면 나타난다. 들어가면 다음 스테이지로, 마지막 스테이지면 클리어.</summary>
    public class ExitPortal : MonoBehaviour
    {
        public static void Create(Vector2 pos, Transform parent)
        {
            Instantiate(GameAssets.Current.exitPortal, pos, Quaternion.identity, parent);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<Player>() != null) GameManager.I.ExitReached();
        }
    }
}
