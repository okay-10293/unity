using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyPuzzle
{
    /// <summary>장식용: 제자리에서 위아래로 천천히 둥실거린다.</summary>
    public class UIBob : MonoBehaviour
    {
        RectTransform rt;
        Vector2 basePos;
        float amplitude, speed, phase;

        public void Init(float amp, float spd, float ph)
        {
            rt = (RectTransform)transform;
            basePos = rt.anchoredPosition;
            amplitude = amp;
            speed = spd;
            phase = ph;
        }

        void Update()
        {
            if (rt == null) return;
            rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(Time.unscaledTime * speed + phase) * amplitude);
        }
    }

    /// <summary>코드로 uGUI를 만들기 위한 작은 도우미 모음.</summary>
    public static class UIKit
    {
        static Font _font;

        /// <summary>한글이 나오는 OS 폰트를 우선 사용한다. (Windows / macOS / Android 대응)</summary>
        public static Font Font
        {
            get
            {
                // 귀여운 글꼴(주아). 파일이 없으면 아래의 컴퓨터 기본 글꼴을 쓴다
                if (_font == null) _font = Resources.Load<Font>("Fonts/Jua-Regular");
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

        /// <summary>모서리 둥글기 (1920x1080 기준 픽셀). 더 둥글게/각지게는 이 값만 바꾸면 된다.</summary>
        const int CornerRadius = 10;

        static Sprite _rounded;

        /// <summary>모서리를 살짝 둥글게 깎는다. 크기가 달라도 둥글기는 같다. (9-slice)</summary>
        public static void Round(Image img)
        {
            if (_rounded == null) _rounded = CreateRoundedSprite(CornerRadius);
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
        }

        static readonly Dictionary<int, Sprite> _roundedByRadius = new Dictionary<int, Sprite>();

        /// <summary>둥글기를 직접 정하는 버전 (장식용 큰 둥근 모서리 등).</summary>
        public static void Round(Image img, int radius)
        {
            Sprite sprite;
            if (!_roundedByRadius.TryGetValue(radius, out sprite))
            {
                sprite = CreateRoundedSprite(radius);
                _roundedByRadius[radius] = sprite;
            }
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }

        /// <summary>장식용 둥근 네모. 클릭을 가로채지 않고, 가운데 기준으로 놓고 기울일 수 있다.</summary>
        public static Image Deco(Transform parent, string name, Color color, Vector2 pos, Vector2 size,
                                 float angle, int radius)
        {
            var img = Panel(parent, name, color);
            Round(img, radius);
            img.raycastTarget = false;
            var c = new Vector2(0.5f, 0.5f);
            Place(img.rectTransform, c, c, pos, size);
            img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
            return img;
        }

        static Sprite _gradient;

        /// <summary>위에서 아래로 색이 변하는 배경. 한 줄짜리 그림을 화면 전체로 늘려 쓴다.</summary>
        public static Sprite GradientSprite(Color top, Color bottom)
        {
            if (_gradient != null) return _gradient;

            const int h = 64;
            var tex = new Texture2D(2, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var pixels = new Color32[2 * h];
            for (int y = 0; y < h; y++)
            {
                // 텍스처는 아래가 y=0
                Color32 c = Color.Lerp(bottom, top, y / (h - 1f));
                pixels[y * 2] = c;
                pixels[y * 2 + 1] = c;
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            _gradient = Sprite.Create(tex, new Rect(0, 0, 2, h), new Vector2(0.5f, 0.5f), 100f);
            return _gradient;
        }

        static Sprite CreateRoundedSprite(int radius)
        {
            int size = radius * 2 + 4;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // 가장 가까운 모서리 원의 중심에서 벗어난 거리로 알파를 정한다 (경계 1px은 부드럽게)
                    float px = x + 0.5f, py = y + 0.5f;
                    float dx = px - Mathf.Clamp(px, radius, size - radius);
                    float dy = py - Mathf.Clamp(py, radius, size - radius);
                    float a = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            float border = radius + 1;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f,
                                 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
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
            Round(img);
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
            Round(bg);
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
            Round(bg);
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
