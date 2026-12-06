using UnityEngine;
using UnityEngine.UI;

namespace DontOpen
{
    /// <summary>
    /// 한글이 나오는 UI 기본 글꼴 (Windows 맑은 고딕 등 OS 글꼴 사용).
    /// 프리팹의 Text 가 Unity 기본 글꼴(LegacyRuntime)이면 게임 시작 시 이 글꼴로 바꿔준다.
    /// 직접 고른 글꼴(.ttf)을 Text 의 Font 칸에 넣으면 그 글꼴이 그대로 쓰인다.
    /// </summary>
    public static class UIFont
    {
        static Font font;

        public static Font Get()
        {
            if (font == null)
                font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Arial" }, 32);
            return font;
        }

        public static void ApplyDefault(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Text>(true))
                if (t.font == null || t.font.name == "LegacyRuntime") t.font = Get();
        }
    }
}
