using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace OnlyPuzzle
{
    /// <summary>
    /// Only Puzzle 의 시작 화면 전체를 코드로 만든다.
    /// - 게임 시작: "시작하시겠습니까?" 확인창이 계속 뜬다 (예/아니오 위치는 매번 랜덤, 아니오는 처음 화면으로)
    /// - 설정: 볼륨은 100 단계, 한 번 누를 때마다 1씩 바뀌고 ▼/▲ 버튼 위치가 서로 바뀐다
    /// </summary>
    public class OnlyPuzzleBootstrap : MonoBehaviour
    {
        const string VolumeKey = "OnlyPuzzle.Volume";

        [Header("처음 볼륨 (0~100)")]
        [SerializeField] int startingVolume = 100;

        static readonly string[] StartMessages =
        {
            "게임을 시작할까요?",
            "정말 지금 게임을 시작할까요?",
            "하다가 안꺼지게 플러그 잘 연결되어 있나요?",
            "노트북이면 충전기는 연결된 거죠?",
            "마우스 배터리는 넉넉한거 확인했죠?",
            "키보드 키 빠진 건 없나요?",
            "디스크 용량은 남아있나요?",
            "헤드셋은 미리 꽂아놓으셨나요?",
            "마우스 패드는 깔려있나요?",
            "의자에 제대로 앉으셨나요?",
            "손가락 스트레칭은 하셨나요?",
            "모니터 밝기는 조절해놓으셨나요?",
            "주변 조명은 너무 어둡진 않나요?",
            "마우스 조작감은 확인했어요?",
            "키보드 반응속도 설정 확인하셨나요?",
            "오늘 컨디션은 괜찮으신가요?",
            "화장실은 다녀오셨어요?",
            "인터넷 연결 상태는 확인하셨나요?",
            "..정말 게임을 지금 시작할까요?",
        };

        // 색상 (일부러 평범하고 깔끔하게)
        static readonly Color Bg = new Color(0.96f, 0.97f, 1f);
        static readonly Color Ink = new Color(0.15f, 0.17f, 0.25f);
        static readonly Color Sub = new Color(0.45f, 0.48f, 0.58f);
        static readonly Color Accent = new Color(0.25f, 0.45f, 0.85f);
        static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f);
        static readonly Color BarBg = new Color(0.85f, 0.87f, 0.93f);

        RectTransform screenLayer;
        RectTransform modalLayer;

        int volume;

        // 설정창 요소
        Text volumeText;
        RectTransform barFill;
        Button downButton;
        Button upButton;
        bool volumeButtonsSwapped;

        void Awake()
        {
            EnsureCamera();
            EnsureEventSystem();
            BuildCanvas();

            volume = Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, startingVolume), 0, 100);
            ApplyVolume();

            ShowMainMenu();
        }

        // ---------------------------------------------------------------- 기본 세팅

        void EnsureCamera()
        {
            if (Camera.main != null) return;

            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;           // 2D 게임
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Bg;
            go.transform.position = new Vector3(0f, 0f, -10f);
            go.AddComponent<AudioListener>();
        }

        void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;

            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        void BuildCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            screenLayer = UIKit.NewRect("Screen", canvasGo.transform);
            UIKit.Stretch(screenLayer);

            modalLayer = UIKit.NewRect("Modal", canvasGo.transform);
            UIKit.Stretch(modalLayer);
        }

        // ---------------------------------------------------------------- 메인 화면

        void ShowMainMenu()
        {
            CloseModal();
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "Only Puzzle", 140, Ink);
            UIKit.Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, 240), new Vector2(1200, 200));

            var sub = UIKit.Label(screenLayer, "차분하게 즐기는 퍼즐 게임", 44, Sub);
            UIKit.Place(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, 110), new Vector2(1200, 80));

            var start = UIKit.MakeButton(screenLayer, "게임 시작", 56, Accent, Color.white, OnStartPressed);
            UIKit.Place((RectTransform)start.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, -80), new Vector2(560, 150));

            var settings = UIKit.MakeButton(screenLayer, "설정", 40, Accent, Color.white, OpenSettings);
            UIKit.Place((RectTransform)settings.transform, new Vector2(1, 1), new Vector2(1, 1),
                        new Vector2(-40, -40), new Vector2(220, 100));
        }

        void ShowGamePlaceholder()
        {
            CloseModal();
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var t = UIKit.Label(screenLayer, "퍼즐 화면은 아직 준비 중입니다.", 64, Ink);
            UIKit.Place(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, 100), new Vector2(1500, 150));

            var back = UIKit.MakeButton(screenLayer, "처음으로", 48, Accent, Color.white, ShowMainMenu);
            UIKit.Place((RectTransform)back.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(0, -80), new Vector2(480, 130));
        }

        // ---------------------------------------------------------------- 게임 시작 확인창

        void OnStartPressed() => AskStart(0);

        void AskStart(int step)
        {
            if (step >= StartMessages.Length)
            {
                ShowGamePlaceholder();
                return;
            }

            ShowDialog(StartMessages[step], "예", "아니오",
                       onYes: () => AskStart(step + 1),
                       onNo: ShowMainMenu);   // 아니오 = 바로 처음 화면으로
        }

        /// <summary>예/아니오 위치는 매번 랜덤. 색도 똑같아서 구분이 안 된다.</summary>
        void ShowDialog(string message, string yesLabel, string noLabel,
                        System.Action onYes, System.Action onNo)
        {
            UIKit.Clear(modalLayer);

            var blocker = UIKit.Panel(modalLayer, "Blocker", Dim);
            UIKit.Stretch(blocker.rectTransform);

            var box = UIKit.Panel(modalLayer, "Dialog", Color.white);
            UIKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(1000, 520));

            var text = UIKit.Label(box.transform, message, 54, Ink);
            UIKit.Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0, -50), new Vector2(900, 230));

            bool swap = Random.value > 0.5f;
            float yesX = swap ? 220f : -220f;
            float noX = -yesX;

            var yes = UIKit.MakeButton(box.transform, yesLabel, 48, Accent, Color.white, onYes);
            UIKit.Place((RectTransform)yes.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(yesX, 60), new Vector2(380, 130));

            var no = UIKit.MakeButton(box.transform, noLabel, 48, Accent, Color.white, onNo);
            UIKit.Place((RectTransform)no.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(noX, 60), new Vector2(380, 130));
        }

        void CloseModal() => UIKit.Clear(modalLayer);

        // ---------------------------------------------------------------- 설정 (볼륨)

        void OpenSettings()
        {
            UIKit.Clear(modalLayer);
            volumeButtonsSwapped = false;

            var blocker = UIKit.Panel(modalLayer, "Blocker", Dim);
            UIKit.Stretch(blocker.rectTransform);

            var box = UIKit.Panel(modalLayer, "Settings", Color.white);
            UIKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(1200, 760));

            var title = UIKit.Label(box.transform, "설정", 64, Ink);
            UIKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0, -40), new Vector2(600, 100));

            volumeText = UIKit.Label(box.transform, "", 52, Ink);
            UIKit.Place(volumeText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0, -170), new Vector2(900, 90));

            // 볼륨 바 (보여주기만 하는 UI, 드래그 불가)
            var barBg = UIKit.Panel(box.transform, "Bar", BarBg);
            UIKit.Place(barBg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(720, 44));

            var fill = UIKit.Panel(barBg.transform, "Fill", Accent);
            barFill = fill.rectTransform;
            barFill.anchorMin = Vector2.zero;
            barFill.anchorMax = new Vector2(1, 1);
            barFill.offsetMin = Vector2.zero;
            barFill.offsetMax = Vector2.zero;

            // - / + 버튼 (양 끝에 있고, 누를 때마다 위치가 서로 바뀐다)
            downButton = UIKit.MakeButton(box.transform, "-", 90, Accent, Color.white,
                                          () => OnVolumeClicked(-1));
            upButton = UIKit.MakeButton(box.transform, "+", 90, Accent, Color.white,
                                        () => OnVolumeClicked(+1));
            LayoutVolumeButtons();

            var close = UIKit.MakeButton(box.transform, "닫기", 44, Accent, Color.white, CloseModal);
            UIKit.Place((RectTransform)close.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(0, 50), new Vector2(360, 110));

            RefreshVolumeUI();
        }

        void OnVolumeClicked(int delta)
        {
            volume = Mathf.Clamp(volume + delta, 0, 100);
            PlayerPrefs.SetInt(VolumeKey, volume);
            ApplyVolume();
            RefreshVolumeUI();

            // 누를 때마다 두 버튼의 위치가 바뀐다
            volumeButtonsSwapped = !volumeButtonsSwapped;
            LayoutVolumeButtons();
        }

        void LayoutVolumeButtons()
        {
            // 설정 상자(가로 1200) 양 끝에 최대한 멀리 떨어뜨려 둔다
            float downX = volumeButtonsSwapped ? 475f : -475f;
            float upX = -downX;

            UIKit.Place((RectTransform)downButton.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(downX, 0), new Vector2(150, 150));
            UIKit.Place((RectTransform)upButton.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(upX, 0), new Vector2(150, 150));
        }

        void RefreshVolumeUI()
        {
            if (volumeText != null) volumeText.text = $"볼륨  {volume} / 100";
            if (barFill != null) barFill.anchorMax = new Vector2(volume / 100f, 1f);
        }

        void ApplyVolume()
        {
            AudioListener.volume = volume / 100f;
        }
    }
}
