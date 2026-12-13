using UnityEngine;

namespace DontOpen
{
    /// <summary>
    /// 플레이어가 닿으면 화면 아래에 안내 창이 뜨고, ENTER / SPACE (패드 A) 를 눌러야 사용되는 물건.
    /// (아이템 받침대, 상점 물건, 떠돌이 상인 보따리)
    /// 이 물건에는 트리거 Collider2D 가 있어야 한다.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        /// <summary>안내 창 제목 (예: 아이템 이름)</summary>
        public abstract string PromptTitle { get; }
        /// <summary>안내 창 설명</summary>
        public abstract string PromptDesc { get; }
        /// <summary>안내 창 그림 (없으면 null)</summary>
        public virtual Sprite PromptIcon => null;
        /// <summary>마지막 줄 (예: "ENTER · SPACE  획득")</summary>
        public abstract string PromptAction(Player p);
        /// <summary>지금 사용할 수 있는지 (false 면 마지막 줄이 붉게 보인다)</summary>
        public virtual bool CanUse(Player p) => true;
        /// <summary>ENTER / SPACE 를 눌렀을 때</summary>
        public abstract void Use(Player p);

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            var p = other.GetComponent<Player>();
            if (p != null) p.AddNearby(this);
        }

        protected virtual void OnTriggerExit2D(Collider2D other)
        {
            var p = other.GetComponent<Player>();
            if (p != null) p.RemoveNearby(this);
        }
    }
}
