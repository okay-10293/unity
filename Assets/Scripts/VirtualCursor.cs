using UnityEngine;
using UnityEngine.UI;

namespace OnlyPuzzle
{
    /// <summary>
    /// 감도를 마음대로 낮출 수 있는 가짜 마우스 커서.
    /// 진짜 커서는 숨기고 매 프레임 화면 가운데로 되돌려 놓은 다음,
    /// 그 사이에 움직인 만큼(x 감도)만 가짜 커서를 움직인다.
    /// (Input System 패키지가 켜져 있을 때만 동작한다.)
    /// </summary>
    public class VirtualCursor : MonoBehaviour
    {
        System.Func<float> speed;     // 1이면 보통 속도, 0.1이면 10% 속도
        VirtualCursorInput input;
        RectTransform cursorRect;
        Vector2 position;
        bool skipNextDelta = true;
        int warpSkipFrames;           // 진짜 커서를 가운데로 옮긴 직후 몇 프레임은 delta를 무시
        bool released;                // ESC로 마우스를 풀어 준 상태

        public void Init(VirtualCursorInput inputOverride, System.Func<float> speedProvider)
        {
            input = inputOverride;
            speed = speedProvider;

            position = new Vector2(Screen.width / 2f, Screen.height / 2f);
            input.Position = position;

            BuildGraphic();
            ApplyLock();
        }

        // 진짜 커서는 창 안에 가둬(Confined) 숨기고, 움직인 양(delta)만 읽는다.
        // 주의: Locked로 하면 유니티 UI가 클릭을 전부 무시하므로 절대 쓰면 안 된다.
        void ApplyLock()
        {
            Cursor.lockState = released ? CursorLockMode.None : CursorLockMode.Confined;
            Cursor.visible = released;
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) return;
            skipNextDelta = true;      // 창에 돌아온 직후의 큰 움직임은 무시
            ApplyLock();
        }

        void OnDestroy()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            // ESC: 마우스 풀기 / 다시 누르면 게임으로
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                released = !released;
                skipNextDelta = true;
                ApplyLock();
                if (cursorRect != null) cursorRect.gameObject.SetActive(!released);
            }

            if (released)
            {
                // 풀려 있는 동안의 클릭이 게임 버튼을 누르지 않게 화면 밖에 둔다
                if (input != null) input.Position = new Vector2(-10000f, -10000f);
                return;
            }

            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && input != null && Application.isFocused)
            {
                if (skipNextDelta)
                {
                    skipNextDelta = false;
                }
                else if (warpSkipFrames > 0)
                {
                    warpSkipFrames--;
                }
                else
                {
                    // 이번 프레임에 진짜 마우스가 움직인 만큼
                    Vector2 delta = mouse.delta.ReadValue();
                    float s = speed != null ? speed() : 1f;
                    position.x = Mathf.Clamp(position.x + delta.x * s, 0f, Screen.width - 1f);
                    position.y = Mathf.Clamp(position.y + delta.y * s, 0f, Screen.height - 1f);
                }

                // 진짜 커서가 창 가장자리에 가까워질 때만 가운데로 되돌려, 계속 움직일 수 있게 한다
                // (매 프레임 되돌리면 위치 갱신이 한 프레임씩 밀려 끊기고 튄다)
                Vector2 real = mouse.position.ReadValue();
                float mx = Screen.width * 0.25f, my = Screen.height * 0.25f;
                if (real.x < mx || real.x > Screen.width - mx || real.y < my || real.y > Screen.height - my)
                {
                    mouse.WarpCursorPosition(new Vector2(Screen.width / 2f, Screen.height / 2f));
                    warpSkipFrames = 2;
                }

                input.Position = position;
            }
#endif
            if (cursorRect != null)
            {
                cursorRect.anchoredPosition = position;
                float size = Mathf.Max(32f, Screen.height * 0.045f);
                cursorRect.sizeDelta = new Vector2(size, size);
            }
        }

        // ---------------------------------------------------------------- 커서 그림

        void BuildGraphic()
        {
            var canvasGo = new GameObject("CursorCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;   // 항상 맨 위

            var imageGo = new GameObject("Cursor", typeof(RectTransform), typeof(Image));
            imageGo.transform.SetParent(canvasGo.transform, false);

            cursorRect = imageGo.GetComponent<RectTransform>();
            cursorRect.anchorMin = Vector2.zero;
            cursorRect.anchorMax = Vector2.zero;
            cursorRect.pivot = new Vector2(0f, 1f);    // 화살표 끝이 마우스 위치

            var image = imageGo.GetComponent<Image>();
            image.sprite = CreateArrowSprite();
            image.raycastTarget = false;
        }

        /// <summary>이미지 파일 없이 코드로 그린 흰색 화살표(검은 테두리).</summary>
        static Sprite CreateArrowSprite()
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;

            // 이미지 좌표: 왼쪽 위가 (0,0), y는 아래로
            var poly = new[]
            {
                new Vector2(1, 1), new Vector2(1, 23), new Vector2(7, 17), new Vector2(12, 27),
                new Vector2(16, 25), new Vector2(11, 15), new Vector2(19, 15),
            };

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var c = new Color32(0, 0, 0, 0);

                    if (Inside(new Vector2(x + 0.5f, y + 0.5f), poly))
                    {
                        c = new Color32(255, 255, 255, 255);
                    }
                    else
                    {
                        for (int oy = -1; oy <= 1 && c.a == 0; oy++)
                        {
                            for (int ox = -1; ox <= 1; ox++)
                            {
                                if (Inside(new Vector2(x + 0.5f + ox * 1.5f, y + 0.5f + oy * 1.5f), poly))
                                {
                                    c = new Color32(0, 0, 0, 255);
                                    break;
                                }
                            }
                        }
                    }

                    pixels[(size - 1 - y) * size + x] = c;   // 텍스처는 아래가 (0,0)
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0f, 1f), 100f);
        }

        static bool Inside(Vector2 p, Vector2[] poly)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                    p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    inside = !inside;
            }
            return inside;
        }
    }
}
