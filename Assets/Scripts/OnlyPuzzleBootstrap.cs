using System.Collections.Generic;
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

        [Header("\"이미 있는 아이디입니다\"가 뜨는 횟수")]
        [SerializeField] int idTakenTimes = 9;

        [Header("\"이미 사용 중인 닉네임입니다\"가 뜨는 횟수 (규칙을 다 통과한 뒤부터 센다)")]
        [SerializeField] int nickTakenTimes = 3;

        [Header("아이디/비밀번호가 맞아도 \"틀렸다\"고 하는 로그인 횟수")]
        [SerializeField] int loginFakeFailTimes = 5;

        [Header("캡차: 정답을 골라도 \"한 번 더 확인\"이 뜨는 횟수")]
        [SerializeField] int captchaFakeFailTimes = 3;

        [Header("약관 스크롤 속도 (작을수록 답답하다)")]
        [SerializeField] float termsScrollSensitivity = 4f;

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

        static readonly string[] IdTakenMessages =
        {
            "이미 있는 아이디입니다.",
            "이미 있는 아이디입니다.",
            "그것도 이미 있는 아이디입니다.",
            "이미 있는 아이디입니다.\n다른 아이디를 입력해주세요.",
            "이 아이디도 누군가 쓰고 있습니다.",
            "이미 있는 아이디입니다.\n진짜입니다.",
            "아이디가 너무 평범해서 이미 있습니다.",
            "이미 있는 아이디입니다.\n정말로 있습니다.",
            "이미 있는 아이디입니다.\n(1,204,332번째 사용자가 쓰고 있습니다)",
        };

        static readonly string[] CaptchaNames = { "신호등", "횡단보도", "버스", "나무", "소화전" };

        static readonly string[] CaptchaFakeFailMessages =
        {
            "한 번 더 확인해주세요.",
            "인증에 실패했습니다.\n다시 시도해주세요.",
            "아직 로봇일 가능성이 있습니다.\n다시 시도해주세요.",
        };

        static readonly string[] NickTakenMessages =
        {
            "이미 사용 중인 닉네임입니다.",
            "이 닉네임도 이미 사용 중입니다.\n(방금 누군가 사용했습니다)",
            "이미 사용 중인 닉네임입니다.\n한 글자만 바꾸셔도 이미 있을 겁니다.",
        };

        // {0} 자리에 닉네임이 들어간다
        static readonly string[] NickConfirmMessages =
        {
            "닉네임은 한 번 정하면\n바꿀 수 없습니다.\n「{0}」(으)로 정하시겠습니까?",
            "정말 「{0}」(으)로\n하시겠습니까?",
            "나중에 후회하지\n않으시겠습니까?",
            "되돌릴 수 없습니다.\n정말 확실합니까?",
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

        // 로그인 / 캡차 화면 요소
        int loginFakeFails;
        int captchaFakeFails;
        int captchaTarget;
        readonly int[] captchaTypes = new int[9];
        readonly bool[] captchaSelected = new bool[9];
        readonly Image[] captchaOverlays = new Image[9];

        // 닉네임 화면 요소
        InputField nickInput;
        int nickTries;
        int nickTakenShown;

        // 회원가입 / 로그인 화면 요소
        InputField idInput;
        InputField pwInput;
        InputField pwConfirmInput;
        Text triesLabel;
        int idAttempts;
        int signUpTries;
        bool passwordTakenShown;
        readonly List<string> passwordHistory = new List<string>();
        string registeredId;
        string registeredPw;

        // 이용약관 화면 요소
        Button noticeButton;      // 맨 아래에 가면 "약관 7.5조를 따라주세요"로 바뀌는 버튼 (눌러도 아무 일 없음)
        Text noticeLabel;
        bool reachedEnd;
        ScrollRect termsScroll;

        void Awake()
        {
            EnsureCamera();
            EnsureEventSystem();
            BuildCanvas();

            volume = Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, startingVolume), 0, 100);
            ApplyVolume();

            ShowMainMenu();
        }

        void Update()
        {
            // 맨 아래까지 내리면 "동의합니다"가 사라지고 "약관 7.5조를 따라주세요"로 바뀐다
            if (noticeButton != null && termsScroll != null && noticeLabel != null)
            {
                bool longEnough = termsScroll.content.rect.height > termsScroll.viewport.rect.height + 1f;
                bool atBottom = longEnough && termsScroll.verticalNormalizedPosition <= 0.001f;
                if (atBottom != reachedEnd)
                {
                    reachedEnd = atBottom;
                    noticeLabel.text = atBottom ? "약관 7.5조를 따라주세요" : "동의합니다";
                    noticeButton.interactable = atBottom;
                }
            }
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
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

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

        // ---------------------------------------------------------------- 이용약관

        void ShowTerms()
        {
            CloseModal();
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "이용약관", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 40, 1200, 100);

            // 스크롤 영역
            var frame = UIKit.Panel(screenLayer, "TermsFrame", Color.white);
            UIKit.PlaceTopLeft(frame.rectTransform, 160, 170, 1600, 600);

            var viewport = UIKit.Panel(frame.transform, "Viewport", Color.white);
            viewport.rectTransform.anchorMin = Vector2.zero;
            viewport.rectTransform.anchorMax = Vector2.one;
            viewport.rectTransform.offsetMin = Vector2.zero;
            viewport.rectTransform.offsetMax = new Vector2(-30, 0);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = UIKit.NewRect("Content", viewport.transform);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(40, 40, 30, 30);
            layout.spacing = 36;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            foreach (var article in TermsText.BuildArticles())
            {
                if (article.LinkWord == null)
                {
                    UIKit.Label(content, article.Text, 34, Ink, TextAnchor.UpperLeft);
                    continue;
                }

                // 숨은 "동의합니다"가 있는 조항: 본문 + (앞 문구 + 눌러야 하는 글씨) 한 줄
                var block = UIKit.NewRect("HiddenLinkArticle", content);
                var blockLayout = block.gameObject.AddComponent<VerticalLayoutGroup>();
                blockLayout.childControlWidth = true;
                blockLayout.childControlHeight = true;
                blockLayout.childForceExpandWidth = true;
                blockLayout.childForceExpandHeight = false;

                UIKit.Label(block, article.Text, 34, Ink, TextAnchor.UpperLeft);

                var row = UIKit.NewRect("Row", block);
                var rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                rowLayout.spacing = 9;   // 띄어쓰기 한 칸 정도
                rowLayout.childAlignment = TextAnchor.UpperLeft;
                rowLayout.childControlWidth = true;
                rowLayout.childControlHeight = true;
                rowLayout.childForceExpandWidth = false;
                rowLayout.childForceExpandHeight = false;

                var lead = UIKit.Label(row, article.LinkLead, 34, Ink, TextAnchor.UpperLeft);
                lead.horizontalOverflow = HorizontalWrapMode.Overflow;
                MakeHiddenLink(row, article.LinkWord, 34, Ink, ShowLogin);
            }

            // 스크롤바 (가늘다)
            var barImg = UIKit.Panel(frame.transform, "Scrollbar", BarBg);
            var barRt = barImg.rectTransform;
            barRt.anchorMin = new Vector2(1, 0);
            barRt.anchorMax = new Vector2(1, 1);
            barRt.pivot = new Vector2(1, 0.5f);
            barRt.anchoredPosition = Vector2.zero;
            barRt.sizeDelta = new Vector2(24, 0);

            var sliding = UIKit.NewRect("Sliding Area", barRt);
            UIKit.Stretch(sliding);
            var handle = UIKit.Panel(sliding, "Handle", Accent);
            UIKit.Stretch(handle.rectTransform);

            var scrollbar = barImg.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = handle.rectTransform;
            scrollbar.targetGraphic = handle;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            var scroll = frame.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = termsScrollSensitivity;
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            termsScroll = scroll;

            var hint = UIKit.Label(screenLayer, "약관을 끝까지 내려야 동의할 수 있습니다.", 32, Sub);
            UIKit.PlaceTopLeft(hint.rectTransform, 360, 785, 1200, 50);

            // 동의 / 동의하지 않음 (위치는 랜덤)
            bool swap = Random.value > 0.5f;
            float agreeX = swap ? 1000f : 360f;
            float denyX = swap ? 360f : 1000f;

            // 눌러도 아무 일 없는 버튼. 맨 아래에 가면 글씨가 "약관 7.5조를 따라주세요"로 바뀐다
            noticeButton = UIKit.MakeButton(screenLayer, "동의합니다", 48, Accent, Color.white, null);
            noticeButton.interactable = false;
            noticeLabel = noticeButton.GetComponentInChildren<Text>();
            reachedEnd = false;
            UIKit.PlaceTopLeft((RectTransform)noticeButton.transform, agreeX, 860, 560, 130);

            var deny = UIKit.MakeButton(screenLayer, "동의하지 않습니다", 48, Accent, Color.white, ShowMainMenu);
            UIKit.PlaceTopLeft((RectTransform)deny.transform, denyX, 860, 560, 130);
        }

        // ---------------------------------------------------------------- 회원가입 / 로그인

        void ShowSignUp()
        {
            CloseModal();
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            idAttempts = 0;
            signUpTries = 0;
            passwordTakenShown = false;
            passwordHistory.Clear();

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "회원가입", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 40, 1200, 100);

            idInput = AddField("아이디", "사용할 아이디를 입력하세요", 190, false);
            pwInput = AddField("비밀번호", "비밀번호를 입력하세요", 380, true);
            pwConfirmInput = AddField("비밀번호 확인", "비밀번호를 한 번 더 입력하세요", 570, true);

            var join = UIKit.MakeButton(screenLayer, "가입하기", 52, Accent, Color.white, OnSignUpPressed);
            UIKit.PlaceTopLeft((RectTransform)join.transform, 700, 800, 520, 130);

            triesLabel = UIKit.Label(screenLayer, "가입 시도 0회", 32, Sub);
            UIKit.PlaceTopLeft(triesLabel.rectTransform, 660, 950, 600, 50);
        }

        InputField AddField(string label, string placeholder, float y, bool password)
        {
            var l = UIKit.Label(screenLayer, label, 36, Ink, TextAnchor.MiddleLeft);
            UIKit.PlaceTopLeft(l.rectTransform, 460, y, 1000, 60);

            var input = UIKit.MakeInput(screenLayer, placeholder, 40, password);
            UIKit.PlaceTopLeft((RectTransform)input.transform, 460, y + 60, 1000, 100);
            return input;
        }

        void OnSignUpPressed()
        {
            signUpTries++;
            triesLabel.text = $"가입 시도 {signUpTries}회";

            string id = idInput.text.Trim();
            if (id.Length == 0)
            {
                ShowNotice("아이디를 입력해주세요.");
                return;
            }

            // 아이디는 한동안 무조건 "이미 있는 아이디"
            if (idAttempts < idTakenTimes)
            {
                string msg = IdTakenMessages[Mathf.Min(idAttempts, IdTakenMessages.Length - 1)];
                idAttempts++;
                ShowNotice(msg);
                return;
            }

            // 비밀번호 규칙은 한 번에 하나씩만 알려준다
            string pw = pwInput.text;
            string problem = PasswordChecker.Check(pw, id);
            if (problem != null)
            {
                pwConfirmInput.text = "";   // 확인 칸은 비워버린다
                ShowNotice(problem);
                return;
            }

            if (pwConfirmInput.text != pw)
            {
                ShowNotice("비밀번호 확인이 일치하지 않습니다.");
                return;
            }

            if (passwordHistory.Contains(pw))
            {
                pwConfirmInput.text = "";
                ShowNotice("이전에 입력하셨던 비밀번호입니다.\n새로운 비밀번호를 만들어주세요.");
                return;
            }

            if (!passwordTakenShown)
            {
                passwordTakenShown = true;
                passwordHistory.Add(pw);
                pwConfirmInput.text = "";
                ShowNotice("다른 회원이 이미 사용 중인 비밀번호입니다.\n다른 비밀번호를 입력해주세요.");
                return;
            }

            registeredId = id;
            registeredPw = pw;
            ShowNotice("가입이 완료되었습니다.\n닉네임을 정해주세요.", ShowNickname);
        }

        void ShowLogin()
        {
            CloseModal();
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;
            loginFakeFails = 0;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "로그인", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 40, 1200, 100);

            idInput = AddField("아이디", "아이디", 250, false);
            pwInput = AddField("비밀번호", "비밀번호", 440, true);

            var login = UIKit.MakeButton(screenLayer, "로그인", 52, Accent, Color.white, OnLoginPressed);
            UIKit.PlaceTopLeft((RectTransform)login.transform, 700, 700, 520, 130);

            // 처음엔 "계정이 없으신가요?", 가입을 마치고 돌아온 뒤에는 "잊으셨습니까?"
            bool hasAccount = registeredId != null;
            string hintText = hasAccount ? "아이디 또는 비밀번호를 잊으셨습니까?" : "아직 계정이 없으신가요?";
            string linkText = hasAccount ? "그럼 회원가입하세요" : "회원가입하기";

            var hint = UIKit.Label(screenLayer, hintText, 32, Sub);
            UIKit.PlaceTopLeft(hint.rectTransform, 560, 865, 800, 50);

            var signUp = UIKit.MakeButton(screenLayer, linkText, 44, Color.white, Accent, ShowSignUp);
            var outline = signUp.gameObject.AddComponent<Outline>();
            outline.effectColor = Accent;
            outline.effectDistance = new Vector2(3f, -3f);
            UIKit.PlaceTopLeft((RectTransform)signUp.transform, 700, 925, 520, 100);
        }

        void OnLoginPressed()
        {
            string id = idInput.text.Trim();
            string pw = pwInput.text;

            // 계정이 아직 없으면 당연히 실패
            if (registeredId == null)
            {
                ShowNotice("존재하지 않는 아이디입니다.");
                return;
            }

            if (id != registeredId || pw != registeredPw)
            {
                ShowNotice("아이디 또는 비밀번호가 일치하지 않습니다.");
                return;
            }

            // 맞게 입력해도 한동안은 틀렸다고 한다
            if (loginFakeFails < loginFakeFailTimes)
            {
                loginFakeFails++;
                ShowNotice("아이디 또는 비밀번호가 일치하지 않습니다.");
                return;
            }

            ShowCaptcha();
        }

        // ---------------------------------------------------------------- 닉네임

        void ShowNickname()
        {
            CloseModal();
            UIKit.Clear(screenLayer);
            nickTries = 0;
            nickTakenShown = 0;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "닉네임 설정", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 40, 1200, 100);

            nickInput = AddField("닉네임", "사용할 닉네임을 입력하세요", 300, false);

            var hint = UIKit.Label(screenLayer, "닉네임은 한 번 정하면 바꿀 수 없습니다.", 32, Sub);
            UIKit.PlaceTopLeft(hint.rectTransform, 460, 530, 1000, 50);

            var ok = UIKit.MakeButton(screenLayer, "확인", 52, Accent, Color.white, OnNicknamePressed);
            UIKit.PlaceTopLeft((RectTransform)ok.transform, 700, 700, 520, 130);

            triesLabel = UIKit.Label(screenLayer, "닉네임 시도 0회", 32, Sub);
            UIKit.PlaceTopLeft(triesLabel.rectTransform, 660, 850, 600, 50);
        }

        void OnNicknamePressed()
        {
            nickTries++;
            triesLabel.text = $"닉네임 시도 {nickTries}회";

            string nick = nickInput.text;   // 공백도 규칙에 걸리도록 Trim 하지 않는다

            // 규칙은 한 번에 하나씩
            string problem = NicknameChecker.Check(nick, registeredId);
            if (problem != null)
            {
                ShowNotice(problem);
                return;
            }

            // 규칙을 다 통과해도 한동안은 "이미 사용 중"
            if (nickTakenShown < nickTakenTimes)
            {
                string msg = NickTakenMessages[Mathf.Min(nickTakenShown, NickTakenMessages.Length - 1)];
                nickTakenShown++;
                ShowNotice(msg);
                return;
            }

            AskNickConfirm(nick, 0);
        }

        void AskNickConfirm(string nick, int step)
        {
            if (step >= NickConfirmMessages.Length)
            {
                ShowNotice($"닉네임이 「{nick}」(으)로\n설정되었습니다.\n(이 닉네임은 게임에서 사용되지 않습니다)",
                           ShowLogin);
                return;
            }

            ShowDialog(string.Format(NickConfirmMessages[step], nick), "예", "아니오",
                       onYes: () => AskNickConfirm(nick, step + 1),
                       onNo: () =>
                       {
                           CloseModal();
                           nickInput.text = "";   // 아니오를 누르면 처음부터
                       });
        }

        // ---------------------------------------------------------------- 캡차

        /// <summary>1단계: "로봇이 아닙니다" 체크박스</summary>
        void ShowCaptcha()
        {
            CloseModal();
            UIKit.Clear(screenLayer);
            captchaFakeFails = 0;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "계속하려면 확인이 필요합니다", 56, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 280, 1200, 100);

            var card = UIKit.Panel(screenLayer, "CaptchaCard", Color.white);
            AddOutline(card.gameObject);
            UIKit.PlaceTopLeft(card.rectTransform, 560, 430, 800, 160);

            var cardButton = card.gameObject.AddComponent<Button>();
            cardButton.targetGraphic = card;
            cardButton.onClick.AddListener(ShowCaptchaChallenge);

            var checkbox = UIKit.Panel(card.transform, "Checkbox", Color.white);
            AddOutline(checkbox.gameObject);
            UIKit.Place(checkbox.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f),
                        new Vector2(50, 0), new Vector2(70, 70));

            var label = UIKit.Label(card.transform, "로봇이 아닙니다", 48, Ink, TextAnchor.MiddleLeft);
            UIKit.Place(label.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f),
                        new Vector2(170, 0), new Vector2(600, 100));
        }

        /// <summary>2단계: 3x3 이미지 선택. 정답을 골라도 몇 번은 실패시킨다.</summary>
        void ShowCaptchaChallenge()
        {
            CloseModal();
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            // 새 문제 만들기 (정답 칸이 최소 2개)
            captchaTarget = Random.Range(0, CaptchaNames.Length);
            int targets = 0;
            for (int i = 0; i < 9; i++)
            {
                captchaTypes[i] = Random.Range(0, CaptchaNames.Length);
                captchaSelected[i] = false;
                if (captchaTypes[i] == captchaTarget) targets++;
            }
            while (targets < 2)
            {
                int k = Random.Range(0, 9);
                if (captchaTypes[k] == captchaTarget) continue;
                captchaTypes[k] = captchaTarget;
                targets++;
            }

            var card = UIKit.Panel(screenLayer, "CaptchaCard", Color.white);
            AddOutline(card.gameObject);
            UIKit.PlaceTopLeft(card.rectTransform, 550, 20, 820, 990);

            var header = UIKit.Panel(screenLayer, "Header", Accent);
            UIKit.PlaceTopLeft(header.rectTransform, 550, 20, 820, 170);

            var headerText = UIKit.Label(header.transform,
                "다음 이미지에서\n<b>" + CaptchaNames[captchaTarget] + "</b>이(가) 있는 모든 칸을 선택하세요",
                42, Color.white);
            UIKit.Stretch(headerText.rectTransform);

            for (int i = 0; i < 9; i++)
            {
                int idx = i;
                float x = 650 + (i % 3) * 210;
                float y = 210 + (i / 3) * 210;

                var tile = UIKit.Panel(screenLayer, "Tile", new Color(0.86f, 0.89f, 0.93f));
                UIKit.PlaceTopLeft(tile.rectTransform, x, y, 200, 200);
                DrawCaptchaIcon(tile.transform, captchaTypes[i]);

                var overlay = UIKit.Panel(tile.transform, "Selected", new Color(0.25f, 0.45f, 0.85f, 0.5f));
                UIKit.Stretch(overlay.rectTransform);
                overlay.raycastTarget = false;
                overlay.gameObject.SetActive(false);
                captchaOverlays[i] = overlay;

                var tileButton = tile.gameObject.AddComponent<Button>();
                tileButton.targetGraphic = tile;
                tileButton.transition = Selectable.Transition.None;
                tileButton.onClick.AddListener(() =>
                {
                    captchaSelected[idx] = !captchaSelected[idx];
                    captchaOverlays[idx].gameObject.SetActive(captchaSelected[idx]);
                });
            }

            var skip = UIKit.MakeButton(screenLayer, "건너뛰기", 40, new Color(0.6f, 0.62f, 0.7f), Color.white, OnCaptchaSkip);
            UIKit.PlaceTopLeft((RectTransform)skip.transform, 650, 870, 290, 110);

            var submit = UIKit.MakeButton(screenLayer, "확인", 44, Accent, Color.white, OnCaptchaSubmit);
            UIKit.PlaceTopLeft((RectTransform)submit.transform, 980, 870, 290, 110);
        }

        void OnCaptchaSkip()
        {
            ShowNotice("건너뛰기는 로봇만 할 수 있습니다.\n로봇이시군요.", ShowCaptchaChallenge);
        }

        void OnCaptchaSubmit()
        {
            bool correct = true;
            for (int i = 0; i < 9; i++)
            {
                bool isTarget = captchaTypes[i] == captchaTarget;
                if (isTarget != captchaSelected[i]) correct = false;
            }

            if (!correct)
            {
                ShowNotice("선택이 올바르지 않습니다.\n새로운 이미지로 다시 시도합니다.", ShowCaptchaChallenge);
                return;
            }

            // 정답을 골라도 몇 번은 실패
            if (captchaFakeFails < captchaFakeFailTimes)
            {
                string msg = CaptchaFakeFailMessages[Mathf.Min(captchaFakeFails, CaptchaFakeFailMessages.Length - 1)];
                captchaFakeFails++;
                ShowNotice(msg, ShowCaptchaChallenge);
                return;
            }

            ShowNotice("인증되었습니다.\n당신은 로봇이 아닙니다.", ShowGamePlaceholder);
        }

        static void AddOutline(GameObject go)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.7f, 0.73f, 0.85f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);
        }

        static void CaptchaBox(Transform parent, Color c, float cx, float cy, float w, float h)
        {
            var img = UIKit.Panel(parent, "Shape", c);
            UIKit.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        new Vector2(cx, cy), new Vector2(w, h));
        }

        /// <summary>이미지 파일 없이 사각형 몇 개로 그린 간단한 그림. (타일 크기 200x200 기준)</summary>
        static void DrawCaptchaIcon(Transform tile, int type)
        {
            switch (type)
            {
                case 0: // 신호등
                    CaptchaBox(tile, new Color(0.2f, 0.2f, 0.22f), 0, 0, 70, 150);
                    CaptchaBox(tile, new Color(0.9f, 0.2f, 0.2f), 0, 45, 36, 36);
                    CaptchaBox(tile, new Color(0.95f, 0.8f, 0.2f), 0, 0, 36, 36);
                    CaptchaBox(tile, new Color(0.2f, 0.75f, 0.35f), 0, -45, 36, 36);
                    break;
                case 1: // 횡단보도
                    CaptchaBox(tile, new Color(0.35f, 0.35f, 0.38f), 0, 0, 200, 200);
                    for (int k = -2; k <= 2; k++)
                        CaptchaBox(tile, Color.white, 0, k * 38, 170, 22);
                    break;
                case 2: // 버스
                    CaptchaBox(tile, new Color(0.98f, 0.8f, 0.15f), 0, -5, 170, 100);
                    CaptchaBox(tile, new Color(0.55f, 0.75f, 0.95f), -50, 15, 36, 32);
                    CaptchaBox(tile, new Color(0.55f, 0.75f, 0.95f), 0, 15, 36, 32);
                    CaptchaBox(tile, new Color(0.55f, 0.75f, 0.95f), 50, 15, 36, 32);
                    CaptchaBox(tile, new Color(0.2f, 0.2f, 0.22f), -50, -58, 34, 34);
                    CaptchaBox(tile, new Color(0.2f, 0.2f, 0.22f), 50, -58, 34, 34);
                    break;
                case 3: // 나무
                    CaptchaBox(tile, new Color(0.45f, 0.3f, 0.15f), 0, -55, 30, 70);
                    CaptchaBox(tile, new Color(0.2f, 0.6f, 0.25f), 0, 25, 120, 110);
                    break;
                default: // 소화전
                    CaptchaBox(tile, new Color(0.85f, 0.15f, 0.15f), 0, -10, 60, 110);
                    CaptchaBox(tile, new Color(0.6f, 0.08f, 0.08f), 0, 52, 80, 24);
                    CaptchaBox(tile, new Color(0.7f, 0.7f, 0.72f), -42, 10, 26, 22);
                    CaptchaBox(tile, new Color(0.7f, 0.7f, 0.72f), 42, 10, 26, 22);
                    break;
            }
        }

        /// <summary>확인 버튼 하나짜리 알림창.</summary>
        void ShowNotice(string message, System.Action onOk = null)
        {
            UIKit.Clear(modalLayer);

            var blocker = UIKit.Panel(modalLayer, "Blocker", Dim);
            UIKit.Stretch(blocker.rectTransform);

            var box = UIKit.Panel(modalLayer, "Notice", Color.white);
            UIKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(1100, 480));

            var text = UIKit.Label(box.transform, message, 48, Ink);
            UIKit.Place(text.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0, -40), new Vector2(1000, 250));

            var ok = UIKit.MakeButton(box.transform, "확인", 48, Accent, Color.white, () =>
            {
                CloseModal();
                if (onOk != null) onOk();
            });
            UIKit.Place((RectTransform)ok.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(0, 50), new Vector2(360, 120));
        }

        /// <summary>본문과 똑같은 글씨체·색이고, 눌러도 눈에 띄는 반응이 없는 링크.</summary>
        static Button MakeHiddenLink(Transform parent, string label, int size, Color color, System.Action onClick)
        {
            var t = UIKit.Label(parent, label, size, color, TextAnchor.UpperLeft);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.raycastTarget = true;

            var btn = t.gameObject.AddComponent<Button>();
            btn.targetGraphic = t;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => onClick());
            return btn;
        }

        void ShowGamePlaceholder()
        {
            CloseModal();
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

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
                ShowTerms();   // 확인창을 다 통과하면 이용약관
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
