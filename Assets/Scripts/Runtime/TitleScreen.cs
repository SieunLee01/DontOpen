using UnityEngine;
using UnityEngine.UI;

namespace DontOpen
{
    /// <summary>
    /// 타이틀 화면 (Assets/Prefabs/UI/TitleScreen 프리팹).
    /// 프리팹 구조:
    ///   TitleScreen (Canvas)
    ///    ├ Background   — 배경 일러스트 (화면을 꽉 채움)
    ///    ├ Shade        — 시작 안내 글자가 잘 보이게 아래쪽을 어둡게 하는 반투명 띠
    ///    ├ Logo         — 로고 이미지. Source Image 칸이 비어 있으면 게임에서 숨겨지고 LogoText 가 대신 보인다
    ///    ├ LogoText     — 글자로 된 제목 "열지 마!" (로고 이미지를 넣으면 자동으로 숨겨짐)
    ///    ├ Subtitle     — "DO NOT OPEN"
    ///    ├ Tagline      — 한 줄 소개
    ///    └ PressStart   — "ENTER 또는 SPACE 로 시작" (깜빡임)
    /// 위치·크기·글자는 프리팹을 열어서 눈으로 보며 바꾸면 된다.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        public Image background;
        public Image logo;
        public Text logoText;
        public Text pressStart;
        [Tooltip("시작 안내 문구가 깜빡이는 속도")]
        public float blinkSpeed = 2.5f;

        void Awake()
        {
            UIFont.ApplyDefault(gameObject);
            RefreshLogo();
        }

        /// <summary>로고 이미지가 있으면 이미지를, 없으면 글자 제목을 보여준다.</summary>
        public void RefreshLogo()
        {
            bool hasLogo = logo != null && logo.sprite != null;
            if (logo != null) logo.gameObject.SetActive(hasLogo);
            if (logoText != null) logoText.gameObject.SetActive(!hasLogo);
        }

        void Update()
        {
            if (pressStart != null)
            {
                var c = pressStart.color;
                c.a = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * blinkSpeed));
                pressStart.color = c;
            }
            // 로고가 숨 쉬듯 살짝 커졌다 작아짐
            var target = (logo != null && logo.gameObject.activeSelf) ? logo.transform : logoText != null ? logoText.transform : null;
            if (target != null) target.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 1.5f) * 0.015f);
        }

        public void Show(bool on) => gameObject.SetActive(on);
    }
}
