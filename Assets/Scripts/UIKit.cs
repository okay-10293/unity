using System;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyPuzzle
{
    /// <summary>코드로 uGUI를 만들기 위한 작은 도우미 모음.</summary>
    public static class UIKit
    {
        static Font _font;

        /// <summary>한글이 나오는 OS 폰트를 우선 사용한다. (Windows / macOS / Android 대응)</summary>
        public static Font Font
        {
            get
            {
                if (_font == null)
                {
                    _font = Font.CreateDynamicFontFromOSFont(new[]
                    {
                        "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo",
                        "NanumGothic", "Noto Sans CJK KR", "Noto Sans KR", "Arial"
                    }, 40);
                }
                return _font;
            }
        }

        public static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        /// <summary>1920x1080 캔버스의 왼쪽 위를 (0,0)으로 보고 배치한다.</summary>
        public static void PlaceTopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            Place(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, h));
        }

        public static Image Panel(Transform parent, string name, Color color)
        {
            var rt = NewRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color,
                                 TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = NewRect("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.alignByGeometry = true;      // 폰트 여백이 아니라 실제 글자 모양 기준으로 정렬 (버튼 글씨가 치우치는 것 방지)
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button MakeButton(Transform parent, string label, int fontSize,
                                        Color bg, Color fg, Action onClick)
        {
            var img = Panel(parent, label + " Button", bg);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.selectedColor = Color.white;
            btn.colors = colors;

            var text = Label(img.transform, label, fontSize, fg);
            Stretch(text.rectTransform);

            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        public static InputField MakeInput(Transform parent, string placeholder, int fontSize, bool password)
        {
            var bg = Panel(parent, "Input", Color.white);
            var outline = bg.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.7f, 0.73f, 0.85f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);

            var input = bg.gameObject.AddComponent<InputField>();
            input.targetGraphic = bg;

            var text = Label(bg.transform, "", fontSize, new Color(0.15f, 0.17f, 0.25f), TextAnchor.MiddleLeft);
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(24, 8);
            text.rectTransform.offsetMax = new Vector2(-24, -8);

            var ph = Label(bg.transform, placeholder, fontSize, new Color(0.6f, 0.62f, 0.7f), TextAnchor.MiddleLeft);
            ph.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(ph.rectTransform);
            ph.rectTransform.offsetMin = new Vector2(24, 8);
            ph.rectTransform.offsetMax = new Vector2(-24, -8);

            input.textComponent = text;
            input.placeholder = ph;
            input.lineType = InputField.LineType.SingleLine;
            input.contentType = password ? InputField.ContentType.Password : InputField.ContentType.Standard;
            input.characterLimit = 40;
            return input;
        }

        /// <summary>여러 줄을 쓸 수 있는 입력칸 (설문조사 주관식용).</summary>
        public static InputField MakeMultilineInput(Transform parent, string placeholder, int fontSize)
        {
            var bg = Panel(parent, "MultilineInput", Color.white);
            var outline = bg.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.7f, 0.73f, 0.85f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);

            var input = bg.gameObject.AddComponent<InputField>();
            input.targetGraphic = bg;

            var text = Label(bg.transform, "", fontSize, new Color(0.15f, 0.17f, 0.25f), TextAnchor.UpperLeft);
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(20, 12);
            text.rectTransform.offsetMax = new Vector2(-20, -12);

            var ph = Label(bg.transform, placeholder, fontSize, new Color(0.6f, 0.62f, 0.7f), TextAnchor.UpperLeft);
            ph.horizontalOverflow = HorizontalWrapMode.Wrap;
            ph.verticalOverflow = VerticalWrapMode.Truncate;
            Stretch(ph.rectTransform);
            ph.rectTransform.offsetMin = new Vector2(20, 12);
            ph.rectTransform.offsetMax = new Vector2(-20, -12);

            input.textComponent = text;
            input.placeholder = ph;
            input.lineType = InputField.LineType.MultiLineNewline;
            input.contentType = InputField.ContentType.Standard;
            input.characterLimit = 600;
            return input;
        }

        static Sprite _triangleUp, _triangleDown;

        /// <summary>이미지 파일 없이 코드로 그린 흰색 삼각형 (위 화살표 / 아래 화살표).</summary>
        public static Sprite TriangleSprite(bool pointUp)
        {
            if (pointUp && _triangleUp != null) return _triangleUp;
            if (!pointUp && _triangleDown != null) return _triangleDown;

            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                // 텍스처는 아래가 y=0. v: 0(아래) ~ 1(위)
                float v = (y + 0.5f) / size;
                float halfWidth = (pointUp ? (1f - v) : v) * size * 0.5f;

                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - size * 0.5f);
                    pixels[y * size + x] = dx <= halfWidth
                        ? new Color32(255, 255, 255, 255)
                        : new Color32(255, 255, 255, 0);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            if (pointUp) _triangleUp = sprite; else _triangleDown = sprite;
            return sprite;
        }

        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
        }
    }
}
