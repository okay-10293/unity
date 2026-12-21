using System.Collections;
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

        [Header("마지막 슬라이드 퍼즐 한 변의 칸 수 (3이면 8퍼즐, 4이면 15퍼즐)")]
        [SerializeField] int slidePuzzleSize = 3;

        // 처음 마우스 감도 (실제 속도 %, 100이 보통 속도). 낮을수록 답답하다.
        // 씬에 저장된 옛 값에 덮어쓰이지 않도록 인스펙터 값이 아니라 코드 상수로 둔다.
        const int MouseSensitivityAtStart = 2;

        // 설정창에서 올릴 수 있는 감도 단계 (실제 %): 2 -> 5(첫 +3) -> 10 -> 15 ... -> 100 (이후 5씩)
        // 화면 표기는 단계 번호라서 0 ~ 20 으로 보인다 (0 = 실제 2%, 20 = 실제 100%).
        static readonly int[] MouseSensitivityLevels = BuildMouseSensitivityLevels();

        static int[] BuildMouseSensitivityLevels()
        {
            var list = new System.Collections.Generic.List<int> { MouseSensitivityAtStart };
            for (int v = 5; v <= 100; v += 5) list.Add(v);
            return list.ToArray();
        }

        [Header("\"이미 있는 아이디입니다\"가 뜨는 서로 다른 아이디의 수 (같은 아이디는 횟수에 안 센다)")]
        [SerializeField] int idTakenIdCount = 5;

        [Header("\"이미 사용 중인 닉네임입니다\"가 뜨는 횟수 (규칙을 다 통과한 뒤부터 센다)")]
        [SerializeField] int nickTakenTimes = 3;

        [Header("아이디/비밀번호가 맞아도 \"틀렸다\"고 하는 로그인 횟수")]
        [SerializeField] int fakeLoginFailures = 1;

        [Header("캡차: 정답을 입력해도 일부러 실패시키는 횟수")]
        [SerializeField] int captchaCorrectRejects = 2;

        [Header("캡차: 진짜로 틀린 횟수가 이만큼 되면 그냥 통과")]
        [SerializeField] int captchaWrongToPass = 5;

        [Header("로딩 중 연결이 끊겨서 처음으로 돌아가는 횟수 (그 뒤로는 정상 로딩)")]
        [SerializeField] int loadingFailTimes = 1;

        [Header("개인정보 동의 목록 스크롤 속도 (작을수록 답답하다)")]
        [SerializeField] float consentScrollSensitivity = 48f;

        [Header("광고 길이(초). 1번 광고를 끝까지 보면 바로 2번 광고가 나온다")]
        [SerializeField] float adOneSeconds = 60f;
        [SerializeField] float adTwoSeconds = 45f;

        [Header("1번 광고: 이 시간(초)이 지나면 '광고 다시보기'로 바뀐다 / 2번 광고: 이 시간(초) 뒤에 '광고 건너뛰기'가 나온다")]
        [SerializeField] float adOneReplayAt = 30f;
        [SerializeField] float adTwoSkipAt = 20f;

        [Header("설문조사 목록 스크롤 속도 (작을수록 답답하다)")]
        [SerializeField] float surveyScrollSensitivity = 96f;

        [Header("약관 스크롤 속도 (작을수록 답답하다)")]
        [SerializeField] float termsScrollSensitivity = 9.6f;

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

        // 서로 다른 아이디를 넣을 때마다 순서대로 하나씩
        static readonly string[] IdTakenMessages =
        {
            "이미 있는 아이디입니다.",
            "그것도 이미 있는 아이디입니다.",
            "이 아이디도 누군가 쓰고 있습니다.",
            "이미 있는 아이디입니다.\n정말로 있습니다.",
            "이미 있는 아이디입니다.\n(1,204,332번째 사용자가 쓰고 있습니다)",
        };

        // 같은 아이디로 딱 6번째 시도했을 때만 (1~5번째는 처음과 같은 문구)
        const string IdRepeatFinalMessage = "진짜 있다니까요.\n아이디 좀 바꾸세요.";

        // 캡차 실패 문구는 하나로 통일 (진짜 틀린 건지, 일부러 실패시킨 건지 구분이 안 되게)
        const string CaptchaFailMessage = "인증에 실패했습니다.\n다시 시도해주세요.";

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

        static readonly (string text, bool required)[] ConsentItems =
        {
            ("[필수] 개인정보 수집 및 이용에 동의합니다.", true),
            ("[필수] 개인정보 제3자 제공에 동의합니다.", true),
            ("[선택] 마케팅 정보 수신에 동의합니다.", false),
            ("[필수] 만 14세 이상입니다.", true),
            ("[필수] 개인정보 처리 위탁에 동의합니다.", true),
            ("[선택] 야간 광고성 정보 수신에 동의합니다.", false),
            ("[선택] 맞춤형 광고를 위한 개인정보 활용에 동의합니다.", false),
            ("[선택] 위치정보 이용에 동의합니다.", false),
            ("[필수] 이용 중 발생하는 짜증에 동의합니다.", true),
            ("[선택] 개발자의 안부 인사 수신에 동의합니다.", false),
            ("[선택] 이벤트 및 혜택 알림 수신에 동의합니다.", false),
            ("[필수] 개인정보 국외 이전에 동의합니다.", true),
            ("[선택] 제3자 광고 파트너와의 정보 공유에 동의합니다.", false),
            ("[필수] 고유식별정보 처리에 동의합니다.", true),
            ("[선택] 설문조사 참여 요청 수신에 동의합니다.", false),
            ("[필수] 서비스 이용 기록 수집에 동의합니다.", true),
            ("[선택] 뉴스레터 수신에 동의합니다.", false),
            ("[필수] 마우스 이동 경로 수집에 동의합니다.", true),
            ("[선택] 생일 축하 메시지 수신에 동의합니다.", false),
            ("[선택] 추첨 이벤트 당첨 시 정보 공개에 동의합니다.", false),
            ("[필수] 약관 변경 시 별도 통지 없이 적용됨에 동의합니다.", true),
            ("[선택] 개발자의 근황 공유 수신에 동의합니다.", false),
            ("[필수] 위 모든 내용을 읽었음을 확인합니다.", true),
            ("[필수] 동의한 내용을 철회할 수 없음에 동의합니다.", true),
        };

        // 게임 내 서비스 제공 동의: 하나를 누르면 위아래 항목도 같이 뒤집힌다 (불 끄기 퍼즐).
        // 필수 19개를 모두 체크하면 된다. (선택 11개는 체크가 되든 안 되든 상관없다)
        // 위아래 연동 말고도 멀리 떨어진 항목끼리의 "숨은 연결"이 있고, 몇 개는 미리 체크된 채로 시작한다.
        // 한 칸씩 띄워 누르기, 필수만 전부 누르기 같은 요령은 안 통한다.
        // (이 배치는 풀 수 있고, 가장 적게 눌러도 11번을 눌러야 한다)
        static readonly (string text, bool required)[] ServiceItems =
        {
            ("[필수] 게임 내 퍼즐 제공 서비스 이용에 동의합니다.", true),
            ("[선택] 게임 내 배경음악 재생에 동의합니다.", false),
            ("[필수] 서비스 제공을 위한 접속 기록 수집에 동의합니다.", true),
            ("[필수] 서비스 중단 및 변경에 동의합니다.", true),
            ("[선택] 서비스 개선을 위한 통계 활용에 동의합니다.", false),
            ("[필수] 서비스 이용 중 광고 노출에 동의합니다.", true),
            ("[선택] 서비스 이용 후기 요청 수신에 동의합니다.", false),
            ("[필수] 점검 시간에 이용이 제한됨에 동의합니다.", true),
            ("[필수] 서비스 제공 범위가 수시로 바뀜에 동의합니다.", true),
            ("[선택] 서비스 이용 시간 기록 공개에 동의합니다.", false),
            ("[필수] 서비스 이용 중 연결이 끊길 수 있음에 동의합니다.", true),
            ("[선택] 신규 서비스 안내 수신에 동의합니다.", false),
            ("[필수] 로딩 지연에 동의합니다.", true),
            ("[필수] 데이터 사용량 발생에 동의합니다.", true),
            ("[선택] 개발자의 응원 메시지 수신에 동의합니다.", false),
            ("[필수] 서비스 품질에 대한 기대를 낮추는 데 동의합니다.", true),
            ("[선택] 베타 기능 사용에 동의합니다.", false),
            ("[필수] 서비스 종료 시 데이터가 사라짐에 동의합니다.", true),
            ("[선택] 서비스 이용 중 화면 녹화에 동의합니다.", false),
            ("[필수] 서비스 제공 조건을 확인했음에 동의합니다.", true),
            ("[필수] 서비스 제공 방식이 개발자 마음대로 정해짐에 동의합니다.", true),
            ("[선택] 서비스 이용 통계 이메일 수신에 동의합니다.", false),
            ("[필수] 이용자의 접속 환경 정보 수집에 동의합니다.", true),
            ("[필수] 서비스 제공 지연에 대해 문의하지 않음에 동의합니다.", true),
            ("[선택] 서비스 만족도 조사 참여에 동의합니다.", false),
            ("[필수] 서비스 이용 중 발생하는 오류를 감수함에 동의합니다.", true),
            ("[필수] 서비스 제공을 위한 화면 밝기 정보 수집에 동의합니다.", true),
            ("[선택] 서비스 이용 중 효과음 재생에 동의합니다.", false),
            ("[필수] 서비스 제공 조건이 수시로 바뀔 수 있음에 동의합니다.", true),
            ("[필수] 위 서비스 제공 조건을 모두 확인했음에 동의합니다.", true),
        };

        // 시작할 때 미리 체크되어 있는 항목 (번호는 0부터). 계산으로 골라서 가장 어렵게 만들었다.
        static readonly int[] ServiceStartChecked = { 2, 4, 5, 12, 15, 20, 21, 25 };

        // 숨은 연결: source 항목을 누르면 target 항목도 함께 뒤집힌다 (번호는 0부터, 항목 번호 - 1)
        static readonly (int source, int target)[] ServiceLinks =
        {
            (27, 15), (26, 17), (4, 14), (6, 19), (1, 6), (14, 19), (11, 2),
            (18, 24), (2, 16), (15, 9), (21, 7), (14, 18), (13, 24), (24, 1),
        };

        // 색상 (일부러 평범하고 깔끔하게)
        static readonly Color Bg = new Color(0.96f, 0.97f, 1f);
        static readonly Color Ink = new Color(0.15f, 0.17f, 0.25f);
        static readonly Color Sub = new Color(0.45f, 0.48f, 0.58f);
        static readonly Color Accent = new Color(0.25f, 0.45f, 0.85f);
        static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f);
        static readonly Color BarBg = new Color(0.85f, 0.87f, 0.93f);
        static readonly Color Good = new Color(0.2f, 0.7f, 0.35f);       // 서버 힌트 (초록)

        RectTransform screenLayer;
        RectTransform modalLayer;

        int volume;

        // 설정창 요소
        int mouseSensitivity;                 // 가짜 커서의 속도 (실제 %, 2~100) - 매번 켤 때마다 낮게 시작한다
        VirtualCursorInput virtualCursorInput;
        VirtualCursor virtualCursor;

        // 연결이 끊겨서 처음으로 돌아온 횟수. 한 번이라도 돌아왔으면
        // 아이디 중복, 비밀번호/닉네임 중복, 로그인 실패 같은 "일부러 틀리게 하기"가 사라진다.
        int disconnectCount;
        bool MercyMode => disconnectCount > 0;

        // 보안 키패드 화면 요소
        const int KeypadSize = 100;               // 10 x 10
        const int SecurityLength = 6;
        string securityNumber;                    // 화면에 보이는 6자리
        int securityIndex;                        // 지금까지 맞게 누른 개수
        readonly int[] keypadValues = new int[KeypadSize];
        Text[] keypadTexts;
        Text securityProgress;

        // 광고 화면 요소
        enum AdSkipState { Countdown, Skip, Replay }

        class AdLayout
        {
            public RectTransform Root;
            public Image Bg;
            public float Hue;
            public readonly List<RectTransform> Pulses = new List<RectTransform>();   // 커졌다 작아지는 글씨
            public readonly List<Text> Blinks = new List<Text>();                      // 깜빡이는 글씨
            public RectTransform Marquee;                                              // 흘러가는 글씨
            public float MarqueeY;
            public float MarqueeWidth;
        }

        bool adActive;
        int adIndex;                 // 0: 1분짜리, 1: 45초짜리
        float adElapsed;             // 지금 광고를 본 시간(초)
        bool adSkipHovered;          // 마우스가 건너뛰기 버튼 주변에 있는지
        AdLayout[] adLayouts;
        RectTransform adProgressFill;
        Text adSkipText;

        // 서버 선택 화면 요소
        int serverAnswer;          // 정답 서버 (한 번 정하면 다시 돌아와도 같다)
        int serverCurrent;
        Text serverNumberText;
        Image serverUpImage;
        Image serverDownImage;

        // 서비스 제공 동의 화면 요소
        bool[] serviceChecked;
        Image[] serviceMarks;

        // 개인정보 동의 화면 요소
        bool[] consentChecked;
        Image[] consentMarks;
        ScrollRect consentScroll;
        Coroutine consentScrollRoutine;

        // 로그인 / 캡차 화면 요소
        int loginFakeFails;
        int captchaFakeFails;
        int captchaWrongCount;
        int captchaLength = 6;          // 새로고침을 누를 때마다 글자가 늘어난다 (최대 9)
        string captchaAnswer;
        InputField captchaInput;

        // 닉네임 화면 요소
        InputField nickInput;
        int nickTries;
        int nickTakenShown;

        // 회원가입 / 로그인 화면 요소
        InputField idInput;
        InputField pwInput;
        InputField pwConfirmInput;
        Text triesLabel;
        // 이미 "있다"고 한 아이디와 그 아이디로 시도한 횟수 (대소문자 구분 없음)
        readonly Dictionary<string, int> idTryCounts =
            new Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string, int> idMessageIndex =
            new Dictionary<string, int>(System.StringComparer.OrdinalIgnoreCase);
        int signUpTries;
        bool passwordTakenShown;
        readonly List<string> passwordHistory = new List<string>();
        string registeredId;
        string registeredPw;
        string pendingId;        // 캡차를 통과하기 전의 가입 정보
        string pendingPw;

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

            // 시작하자마자 마우스가 답답하다 (감도는 저장하지 않는다)
            mouseSensitivity = Mathf.Clamp(MouseSensitivityAtStart, 1, 100);
            if (virtualCursorInput != null)
            {
                virtualCursor = new GameObject("VirtualCursor").AddComponent<VirtualCursor>();
                virtualCursor.Init(virtualCursorInput, () => mouseSensitivity / 100f);
                Debug.Log("[OnlyPuzzle] 가짜 마우스 커서 켜짐 (감도 " + mouseSensitivity + "%)");
            }
            else
            {
                Debug.LogWarning("[OnlyPuzzle] 가짜 마우스 커서를 켜지 못했습니다. " +
                                 "Project Settings > Player > Active Input Handling 이 'Both'인지, " +
                                 "씬에 다른 EventSystem이 없는지 확인하세요.");
            }

            ShowMainMenu();
        }

        void Update()
        {
            if (adActive) UpdateAd();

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

        // ---------------------------------------------------------------- 배경음악

        // Assets/Resources/Music/ 의 wav 를 화면마다 바꿔 튼다. 같은 곡이면 끊지 않고 이어서 튼다.
        // 볼륨은 설정의 볼륨(AudioListener.volume)을 그대로 따른다.
        AudioSource musicSource;
        string musicName;
        float nextMusicDelay;

        void PlayMusic(string clipName)
        {
            if (musicName == clipName) return;
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            var clip = Resources.Load<AudioClip>("Music/" + clipName);
            if (clip == null)
            {
                Debug.LogWarning("[OnlyPuzzle] 음악을 찾을 수 없습니다: Resources/Music/" + clipName);
                return;
            }

            musicName = clipName;
            musicSource.Stop();
            musicSource.clip = clip;
            if (nextMusicDelay > 0f) musicSource.PlayDelayed(nextMusicDelay);
            else musicSource.Play();
            nextMusicDelay = 0f;
        }

        void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
            musicName = null;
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
            var existing = FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                existing.sendNavigationEvents = false;
                return;
            }

            var go = new GameObject("EventSystem", typeof(EventSystem));
            // 키보드(Enter/방향키)로 버튼을 누를 수 있으면 광고 건너뛰기, 감도 1% 같은 함정이 다 뚫린다
            go.GetComponent<EventSystem>().sendNavigationEvents = false;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            var module = go.AddComponent<StandaloneInputModule>();
#if ENABLE_INPUT_SYSTEM
            // 진짜 마우스 대신 VirtualCursor의 위치로 버튼/입력창을 누르게 한다
            virtualCursorInput = go.AddComponent<VirtualCursorInput>();
            module.inputOverride = virtualCursorInput;
#endif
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
            // 1920x1080이 어느 화면에서도 잘리지 않고 다 들어오게 맞춘다
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            canvasGo.AddComponent<GraphicRaycaster>();

            // 레터박스: 화면 비율이 16:9가 아니면 남는 곳은 검게 두고, 게임은 가운데 1920x1080 틀 안에만 그린다
            var letterbox = UIKit.Panel(canvasGo.transform, "Letterbox", Color.black);
            UIKit.Stretch(letterbox.rectTransform);

            var frame = UIKit.NewRect("Frame", canvasGo.transform);
            var center = new Vector2(0.5f, 0.5f);
            UIKit.Place(frame, center, center, Vector2.zero, new Vector2(1920, 1080));
            frame.gameObject.AddComponent<RectMask2D>();     // 광고의 흘러가는 글씨가 검은 띠로 새지 않게

            screenLayer = UIKit.NewRect("Screen", frame);
            UIKit.Stretch(screenLayer);

            modalLayer = UIKit.NewRect("Modal", frame);
            UIKit.Stretch(modalLayer);
        }

        // ---------------------------------------------------------------- 메인 화면

        void ShowMainMenu()
        {
            CloseModal();
            PlayMusic("main_calm");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var center = new Vector2(0.5f, 0.5f);

            // 장식 없이 단색 배경, 제목, 버튼만 둔다
            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "Only Puzzle", 168, Ink);
            UIKit.Place(title.rectTransform, center, center, new Vector2(0, 210), new Vector2(1500, 220));

            var sub = UIKit.Label(screenLayer, "차분하게 즐기는 퍼즐 게임", 54, Sub);
            UIKit.Place(sub.rectTransform, center, center, new Vector2(0, 45), new Vector2(1500, 90));

            var start = UIKit.MakeButton(screenLayer, "게임 시작", 64, Accent, Color.white, OnStartPressed);
            UIKit.Place((RectTransform)start.transform, center, center, new Vector2(0, -250), new Vector2(580, 160));

            var settings = UIKit.MakeButton(screenLayer, "설정", 48, Accent, Color.white, OpenSettings);
            UIKit.Place((RectTransform)settings.transform, new Vector2(1, 1), new Vector2(1, 1),
                        new Vector2(-56, -56), new Vector2(240, 108));
        }

        // ---------------------------------------------------------------- 이용약관

        void ShowTerms()
        {
            CloseModal();
            PlayMusic("main_calm");
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "이용약관", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 40, 1200, 100);

            // 스크롤 영역
            var frame = UIKit.Panel(screenLayer, "TermsFrame", Color.white);
            UIKit.Round(frame);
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
                MakeHiddenLink(row, article.LinkWord, 34, Ink, ShowPrivacyConsent);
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

        // ---------------------------------------------------------------- 개인정보 수집 · 이용 동의

        void ShowPrivacyConsent()
        {
            CloseModal();
            PlayMusic("main_calm");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "개인정보 수집 및 이용 동의", 60, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 30, 1200, 100);

            consentChecked = new bool[ConsentItems.Length];
            consentMarks = new Image[ConsentItems.Length];

            // 목록 (스크롤해야 끝까지 보인다)
            var content = BuildScrollArea(360, 160, 1200, 660, consentScrollSensitivity);
            for (int i = 0; i < ConsentItems.Length; i++)
            {
                int index = i;
                var row = UIKit.NewRect("Row", content);
                var layoutElement = row.gameObject.AddComponent<LayoutElement>();
                layoutElement.preferredHeight = 90;
                consentMarks[i] = BuildCheckRow(row, ConsentItems[i].text, () => ToggleConsent(index));
            }

            var ok = UIKit.MakeButton(screenLayer, "동의하고 계속", 48, Accent, Color.white, OnConsentContinue);
            UIKit.PlaceTopLeft((RectTransform)ok.transform, 700, 850, 520, 120);
        }

        /// <summary>체크박스(작은 네모 칸만 눌린다) + 글씨 한 줄. 체크 표시 Image를 돌려준다.</summary>
        Image BuildCheckRow(RectTransform row, string label, System.Action onToggle)
        {
            var box = UIKit.Panel(row, "Checkbox", Color.white);
            AddOutline(box.gameObject);
            UIKit.Place(box.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f),
                        new Vector2(30, 0), new Vector2(60, 60));

            var button = box.gameObject.AddComponent<Button>();
            button.targetGraphic = box;
            button.onClick.AddListener(() => onToggle());

            var mark = UIKit.Panel(box.transform, "Mark", Accent);
            mark.rectTransform.anchorMin = Vector2.zero;
            mark.rectTransform.anchorMax = Vector2.one;
            mark.rectTransform.offsetMin = new Vector2(10, 10);
            mark.rectTransform.offsetMax = new Vector2(-10, -10);
            mark.raycastTarget = false;
            mark.gameObject.SetActive(false);

            var text = UIKit.Label(row, label, 36, Ink, TextAnchor.MiddleLeft);
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.offsetMin = new Vector2(120, 0);
            text.rectTransform.offsetMax = new Vector2(-20, 0);

            return mark;
        }

        /// <summary>세로 스크롤 영역을 만들고 내용을 넣을 Content를 돌려준다.</summary>
        RectTransform BuildScrollArea(float x, float y, float w, float h, float sensitivity)
        {
            var frame = UIKit.Panel(screenLayer, "ScrollFrame", Color.white);
            AddOutline(frame.gameObject);
            UIKit.PlaceTopLeft(frame.rectTransform, x, y, w, h);

            var viewport = UIKit.Panel(frame.transform, "Viewport", Color.white);
            viewport.rectTransform.anchorMin = Vector2.zero;
            viewport.rectTransform.anchorMax = Vector2.one;
            viewport.rectTransform.offsetMin = Vector2.zero;
            viewport.rectTransform.offsetMax = Vector2.zero;     // 스크롤바가 없으니 오른쪽 여백도 없다
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = UIKit.NewRect("Content", viewport.transform);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 15, 15);
            layout.spacing = 24;     // 조항과 조항 사이 틈
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = frame.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport.rectTransform;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = sensitivity;
            consentScroll = scroll;

            return content;
        }

        void ToggleConsent(int index)
        {
            consentChecked[index] = !consentChecked[index];
            RefreshConsent();

            // 하나 고를 때마다 목록이 맨 위로 올라간다 (다음 필수 항목을 찾으려면 다시 내려야 한다)
            if (consentScroll != null)
            {
                if (consentScrollRoutine != null) StopCoroutine(consentScrollRoutine);
                consentScrollRoutine = StartCoroutine(ScrollConsentToTop());
            }
        }

        /// <summary>순간이동이 아니라, 아주 빠르게 쭉 올라가는 것처럼 보이게 한다.</summary>
        IEnumerator ScrollConsentToTop()
        {
            var scroll = consentScroll;
            scroll.StopMovement();

            float start = scroll.verticalNormalizedPosition;
            if (start >= 0.999f)
            {
                scroll.verticalNormalizedPosition = 1f;
                yield break;
            }

            // 올라갈 거리가 멀수록 조금 더 걸리지만 항상 눈 깜짝할 사이
            float distance = (scroll.content.rect.height - scroll.viewport.rect.height) * (1f - start);
            float duration = Mathf.Clamp(distance / 6000f, 0.15f, 0.5f);

            float t = 0f;
            while (t < 1f)
            {
                if (scroll == null) yield break;     // 화면이 바뀌었으면 그만

                t += Time.unscaledDeltaTime / duration;
                float k = Mathf.Clamp01(t);
                float eased = k < 0.5f ? 2f * k * k : 1f - Mathf.Pow(-2f * k + 2f, 2f) / 2f;   // 천천히-빠르게-천천히
                scroll.verticalNormalizedPosition = Mathf.Lerp(start, 1f, eased);
                yield return null;
            }

            if (scroll != null) scroll.verticalNormalizedPosition = 1f;
        }

        void RefreshConsent()
        {
            for (int i = 0; i < consentMarks.Length; i++)
                consentMarks[i].gameObject.SetActive(consentChecked[i]);
        }

        void OnConsentContinue()
        {
            for (int i = 0; i < ConsentItems.Length; i++)
            {
                if (ConsentItems[i].required && !consentChecked[i])
                {
                    // 필수 항목을 빼먹으면 체크가 전부 풀린다
                    ShowNotice("필수 항목에 모두 동의해주세요.", () =>
                    {
                        for (int k = 0; k < consentChecked.Length; k++) consentChecked[k] = false;
                        RefreshConsent();
                    });
                    return;
                }
            }

            ShowServiceConsent();
        }

        // ---------------------------------------------------------------- 게임 내 서비스 제공 동의 (퍼즐)

        void ShowServiceConsent()
        {
            CloseModal();
            PlayMusic("main_calm");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "게임 내 서비스 제공 동의", 60, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 30, 1200, 100);

            serviceChecked = new bool[ServiceItems.Length];
            serviceMarks = new Image[ServiceItems.Length];
            ResetServiceState();      // 몇 개는 미리 체크된 채로 시작한다

            // 개인정보 동의와 같은 목록 틀 (스크롤바 없음)
            var content = BuildScrollArea(360, 160, 1200, 660, consentScrollSensitivity);
            for (int i = 0; i < ServiceItems.Length; i++)
            {
                int index = i;
                var row = UIKit.NewRect("Row", content);
                var layoutElement = row.gameObject.AddComponent<LayoutElement>();
                layoutElement.preferredHeight = 90;
                serviceMarks[i] = BuildCheckRow(row, ServiceItems[i].text, () => ToggleService(index));
            }

            RefreshService();

            var ok = UIKit.MakeButton(screenLayer, "동의하고 계속", 48, Accent, Color.white, OnServiceContinue);
            UIKit.PlaceTopLeft((RectTransform)ok.transform, 700, 850, 520, 120);

            // 처음 상태로 되돌리는 초기화 버튼: 제목 오른쪽 아래, 체크박스 목록 바로 위에 작게
            var reset = UIKit.MakeButton(screenLayer, "초기화", 30, new Color(0.6f, 0.62f, 0.7f), Color.white, OnServiceReset);
            UIKit.PlaceTopLeft((RectTransform)reset.transform, 1400, 98, 160, 54);
        }

        /// <summary>모든 체크를 지우고, 처음에 미리 체크되어 있던 항목만 다시 체크한다.</summary>
        void ResetServiceState()
        {
            for (int i = 0; i < serviceChecked.Length; i++) serviceChecked[i] = false;
            foreach (int checkedIndex in ServiceStartChecked) serviceChecked[checkedIndex] = true;
        }

        void OnServiceReset()
        {
            ResetServiceState();
            RefreshService();
        }

        /// <summary>i번째와 바로 위, 바로 아래 항목, 그리고 숨은 연결로 이어진 항목의 체크를 뒤집는다.</summary>
        void FlipAround(int i)
        {
            for (int j = i - 1; j <= i + 1; j++)
            {
                if (j >= 0 && j < serviceChecked.Length)
                    serviceChecked[j] = !serviceChecked[j];
            }

            foreach (var link in ServiceLinks)
            {
                if (link.source == i)
                    serviceChecked[link.target] = !serviceChecked[link.target];
            }
        }

        int MissingRequiredCount()
        {
            int count = 0;
            for (int i = 0; i < ServiceItems.Length; i++)
                if (ServiceItems[i].required && !serviceChecked[i]) count++;
            return count;
        }

        void ToggleService(int index)
        {
            FlipAround(index);
            RefreshService();
        }

        void RefreshService()
        {
            for (int i = 0; i < serviceMarks.Length; i++)
                serviceMarks[i].gameObject.SetActive(serviceChecked[i]);
        }

        void OnServiceContinue()
        {
            if (MissingRequiredCount() > 0)
            {
                ShowNotice("필수 항목에 모두 동의해주세요.");
                return;
            }

            ShowLogin();
        }

        // ---------------------------------------------------------------- 회원가입 / 로그인

        void ShowSignUp()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            idTryCounts.Clear();
            idMessageIndex.Clear();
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

            if (!MercyMode)
            {
                // 이미 "있다"고 했던 아이디를 또 넣으면 횟수는 안 줄고,
                // 1~5번째는 처음과 같은 문구, 딱 6번째만 "진짜 있다니까요"
                if (idTryCounts.TryGetValue(id, out int tries))
                {
                    tries++;
                    idTryCounts[id] = tries;
                    ShowNotice(tries == 6 ? IdRepeatFinalMessage : IdTakenMessages[idMessageIndex[id]]);
                    return;
                }

                // 서로 다른 아이디가 idTakenIds 개가 될 때까지 무조건 "이미 있는 아이디"
                if (idTryCounts.Count < idTakenIdCount)
                {
                    int msgIndex = Mathf.Min(idTryCounts.Count, IdTakenMessages.Length - 1);
                    idTryCounts[id] = 1;
                    idMessageIndex[id] = msgIndex;
                    ShowNotice(IdTakenMessages[msgIndex]);
                    return;
                }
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

            if (!MercyMode && !passwordTakenShown)
            {
                passwordTakenShown = true;
                passwordHistory.Add(pw);
                pwConfirmInput.text = "";
                ShowNotice("다른 회원이 이미 사용 중인 비밀번호입니다.\n다른 비밀번호를 입력해주세요.");
                return;
            }

            // 아이디와 비밀번호가 다 통과하면, 가입이 끝나기 전에 캡차를 먼저 통과해야 한다
            pendingId = id;
            pendingPw = pw;
            ShowCaptcha();
        }

        /// <summary>캡차를 통과하면 그제서야 계정이 만들어진다.</summary>
        void CompleteSignUp()
        {
            registeredId = pendingId;
            registeredPw = pendingPw;
            ShowNotice("가입이 완료되었습니다.\n닉네임을 정해주세요.", ShowNickname);
        }

        void ShowLogin()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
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
            if (!MercyMode && loginFakeFails < fakeLoginFailures)
            {
                loginFakeFails++;
                ShowNotice("아이디 또는 비밀번호가 일치하지 않습니다.");
                return;
            }

            ShowSecurityKeypad();
        }

        // ---------------------------------------------------------------- 닉네임

        void ShowNickname()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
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
            if (!MercyMode && nickTakenShown < nickTakenTimes)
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

        // 헷갈리는 글자들 (0/O/o, 1/l/I, 5/S/s, 2/Z/z, v/V/w/W, u/U, c/C, k/K, x/X, p/P ...)
        const string CaptchaChars = "0Oo1lI5SsZz2B8vVwWuUcCkKxXpP";

        /// <summary>1단계: "로봇이 아닙니다" 체크박스</summary>
        void ShowCaptcha()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            captchaFakeFails = 0;
            captchaWrongCount = 0;
            captchaLength = 6;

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

        /// <summary>2단계: 일그러진 글자를 보고 그대로 입력. 대소문자까지 맞아야 하고, 맞아도 몇 번은 실패시킨다.</summary>
        void ShowCaptchaChallenge()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            // 새 문제
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < captchaLength; i++)
                sb.Append(CaptchaChars[Random.Range(0, CaptchaChars.Length)]);
            captchaAnswer = sb.ToString();

            var card = UIKit.Panel(screenLayer, "CaptchaCard", Color.white);
            AddOutline(card.gameObject);
            UIKit.PlaceTopLeft(card.rectTransform, 550, 20, 820, 990);

            var header = UIKit.Panel(screenLayer, "Header", Accent);
            UIKit.Round(header);
            UIKit.PlaceTopLeft(header.rectTransform, 550, 20, 820, 170);
            var headerText = UIKit.Label(header.transform,
                "보이는 글자를 그대로 입력하세요", 44, Color.white);
            UIKit.Stretch(headerText.rectTransform);

            // 일그러진 글자 이미지
            var area = UIKit.Panel(screenLayer, "CaptchaImage", new Color(0.94f, 0.94f, 0.96f));
            UIKit.PlaceTopLeft(area.rectTransform, 640, 215, 640, 280);
            area.gameObject.AddComponent<RectMask2D>();
            DrawDistortedText(area.transform, captchaAnswer, 640, 280);

            captchaInput = UIKit.MakeInput(screenLayer, "보이는 글자를 입력하세요", 40, false);
            captchaInput.characterLimit = 12;
            UIKit.PlaceTopLeft((RectTransform)captchaInput.transform, 640, 530, 640, 100);

            var caseHint = UIKit.Label(screenLayer, "(대소문자를 구분합니다)", 30, Sub);
            UIKit.PlaceTopLeft(caseHint.rectTransform, 640, 636, 640, 44);

            var grey = new Color(0.6f, 0.62f, 0.7f);
            var refresh = UIKit.MakeButton(screenLayer, "새로고침", 40, grey, Color.white, OnCaptchaRefresh);
            UIKit.PlaceTopLeft((RectTransform)refresh.transform, 640, 695, 310, 100);

            var skip = UIKit.MakeButton(screenLayer, "건너뛰기", 40, grey, Color.white, OnCaptchaSkip);
            UIKit.PlaceTopLeft((RectTransform)skip.transform, 970, 695, 310, 100);

            var submit = UIKit.MakeButton(screenLayer, "확인", 48, Accent, Color.white, OnCaptchaSubmit);
            UIKit.PlaceTopLeft((RectTransform)submit.transform, 640, 815, 640, 110);
        }

        /// <summary>새로고침: 더 긴 글자로 바뀐다. (쉬워지지 않는다)</summary>
        void OnCaptchaRefresh()
        {
            captchaLength = Mathf.Min(captchaLength + 1, 9);
            ShowCaptchaChallenge();
        }

        void OnCaptchaSkip()
        {
            ShowNotice("건너뛰기는 로봇만 할 수 있습니다.\n로봇이시군요.", ShowCaptchaChallenge);
        }

        void OnCaptchaSubmit()
        {
            string typed = captchaInput.text.Trim();

            if (typed != captchaAnswer)
            {
                captchaWrongCount++;

                // 진짜로 계속 틀리면 사람으로 인정하고 통과시켜 준다
                if (captchaWrongCount >= captchaWrongToPass)
                {
                    ShowNotice("이렇게 틀리는 걸 보니\n사람임이 틀림없군요.", CompleteSignUp);
                    return;
                }

                ShowNotice(CaptchaFailMessage, ShowCaptchaChallenge);
                return;
            }

            // 정답을 입력해도 몇 번은 실패 (문구는 똑같다)
            if (captchaFakeFails < captchaCorrectRejects)
            {
                captchaFakeFails++;
                ShowNotice(CaptchaFailMessage, ShowCaptchaChallenge);
                return;
            }

            ShowNotice("인증되었습니다.", CompleteSignUp);
        }

        static void AddOutline(GameObject go)
        {
            var image = go.GetComponent<Image>();
            if (image != null) UIKit.Round(image);

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.7f, 0.73f, 0.85f, 1f);
            outline.effectDistance = new Vector2(3f, -3f);
        }

        /// <summary>글자마다 크기, 기울기, 높이, 굵기를 다르게 하고 그 위에 방해선과 점을 뿌린다.</summary>
        static void DrawDistortedText(Transform parent, string text, float width, float height)
        {
            int n = text.Length;
            float step = width / (n + 1);
            var center = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < n; i++)
            {
                var color = new Color(Random.Range(0.1f, 0.45f), Random.Range(0.1f, 0.45f), Random.Range(0.2f, 0.55f));
                var t = UIKit.Label(parent, text[i].ToString(), Random.Range(90, 130), color);
                t.fontStyle = (FontStyle)Random.Range(0, 3);   // 보통 / 굵게 / 기울임
                UIKit.Place(t.rectTransform, center, center,
                            new Vector2(-width / 2f + step * (i + 1) + Random.Range(-8f, 8f), Random.Range(-25f, 25f)),
                            new Vector2(140, 170));
                t.rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(-28f, 28f));
            }

            // 글자 위를 가로지르는 선
            for (int i = 0; i < 7; i++)
            {
                var c = Random.Range(0.3f, 0.6f);
                var line = UIKit.Panel(parent, "NoiseLine", new Color(c, c, c + 0.1f, 0.85f));
                line.raycastTarget = false;
                UIKit.Place(line.rectTransform, center, center,
                            new Vector2(Random.Range(-width / 2f, width / 2f), Random.Range(-height / 2f, height / 2f)),
                            new Vector2(Random.Range(250f, 640f), Random.Range(3f, 6f)));
                line.rectTransform.localRotation = Quaternion.Euler(0, 0, Random.Range(-40f, 40f));
            }

            // 점
            for (int i = 0; i < 70; i++)
            {
                var c = Random.Range(0.3f, 0.7f);
                var dot = UIKit.Panel(parent, "NoiseDot", new Color(c, c, c, 0.8f));
                dot.raycastTarget = false;
                float size = Random.Range(5f, 12f);
                UIKit.Place(dot.rectTransform, center, center,
                            new Vector2(Random.Range(-width / 2f, width / 2f), Random.Range(-height / 2f, height / 2f)),
                            new Vector2(size, size));
            }
        }

        // ---------------------------------------------------------------- 서버 선택

        /// <summary>
        /// 서버는 1~1000번. 정답은 딱 하나이고 나머지는 전부 "혼잡합니다".
        /// 위/아래 버튼으로 한 칸씩 움직이거나, 숫자를 눌러 아무 서버로 건너뛴다.
        /// 정답이 더 높으면 위 버튼, 더 낮으면 아래 버튼이 초록색이고, 맞으면 둘 다 초록색이다.
        /// </summary>
        void ShowServerSelect()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);

            if (serverAnswer == 0) serverAnswer = Random.Range(1, 1001);
            do { serverCurrent = Random.Range(1, 1001); } while (serverCurrent == serverAnswer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "서버를 선택하세요", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 120, 1200, 100);

            var label = UIKit.Label(screenLayer, "서버", 100, Ink);
            UIKit.PlaceTopLeft(label.rectTransform, 400, 340, 360, 140);

            // 숫자 부분 (누르면 아무 서버로 건너뛴다)
            var number = UIKit.MakeButton(screenLayer, "0", 100, Color.white, Accent, OnServerNumberClicked);
            AddOutline(number.gameObject);
            UIKit.PlaceTopLeft((RectTransform)number.transform, 780, 340, 360, 140);
            serverNumberText = number.GetComponentInChildren<Text>();

            // 위 / 아래 화살표 버튼: 버튼 바탕은 흰색, 화살표 속 색깔로 힌트를 준다
            var up = UIKit.MakeButton(screenLayer, "", 44, Color.white, Color.white, OnServerUp);
            AddOutline(up.gameObject);
            UIKit.PlaceTopLeft((RectTransform)up.transform, 1200, 330, 260, 70);
            serverUpImage = AddArrow(up.transform, true);

            var down = UIKit.MakeButton(screenLayer, "", 44, Color.white, Color.white, OnServerDown);
            AddOutline(down.gameObject);
            UIKit.PlaceTopLeft((RectTransform)down.transform, 1200, 420, 260, 70);
            serverDownImage = AddArrow(down.transform, false);

            var select = UIKit.MakeButton(screenLayer, "이 서버 선택", 52, Accent, Color.white, OnServerSelect);
            UIKit.PlaceTopLeft((RectTransform)select.transform, 700, 700, 520, 130);

            RefreshServer();
        }

        /// <summary>버튼 가운데에 삼각형 화살표를 올리고, 그 Image를 돌려준다. (색깔은 나중에 바꾼다)</summary>
        static Image AddArrow(Transform button, bool pointUp)
        {
            var arrow = UIKit.Panel(button, "Arrow", Accent);
            arrow.sprite = UIKit.TriangleSprite(pointUp);
            arrow.raycastTarget = false;     // 클릭은 버튼이 받는다
            UIKit.Place(arrow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(64, 44));
            return arrow;
        }

        void RefreshServer()
        {
            serverNumberText.text = serverCurrent.ToString();

            // 힌트: 정답이 더 높으면 위, 더 낮으면 아래, 맞으면 둘 다 화살표 속이 초록색
            // (아니면 평범한 파란색 화살표)
            serverUpImage.color = serverAnswer >= serverCurrent ? Good : Accent;
            serverDownImage.color = serverAnswer <= serverCurrent ? Good : Accent;
        }

        void OnServerUp()
        {
            serverCurrent = Mathf.Min(1000, serverCurrent + 1);
            RefreshServer();
        }

        void OnServerDown()
        {
            serverCurrent = Mathf.Max(1, serverCurrent - 1);
            RefreshServer();
        }

        void OnServerNumberClicked()
        {
            int next;
            do { next = Random.Range(1, 1001); } while (next == serverCurrent);
            serverCurrent = next;
            RefreshServer();
        }

        void OnServerSelect()
        {
            if (serverCurrent != serverAnswer)
            {
                ShowNotice("서버가 혼잡합니다.\n다른 서버를 이용해주세요.");
                return;
            }

            ShowNotice("서버 " + serverCurrent + "에 접속합니다.", ShowLoading);
        }

        // ---------------------------------------------------------------- 보안 키패드

        /// <summary>
        /// 로그인 성공 후 보안 인증. 화면에 6자리 숫자가 보이고, 100칸 키패드로 그 숫자를 입력한다.
        /// 지금 눌러야 할 숫자는 키패드에 딱 한 칸뿐이고 나머지 99칸은 전부 다른 숫자다.
        /// 누를 때마다 키패드가 새로 섞인다. 틀린 칸을 누르면 처음부터 다시 입력한다.
        /// </summary>
        void ShowSecurityKeypad()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var digits = new System.Text.StringBuilder();
            for (int i = 0; i < SecurityLength; i++) digits.Append(Random.Range(0, 10));
            securityNumber = digits.ToString();
            securityIndex = 0;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "보안 인증", 64, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 20, 1200, 80);

            var guide = UIKit.Label(screenLayer, "화면에 보이는 숫자 6자리를 아래 키패드로 입력하세요", 34, Sub);
            UIKit.PlaceTopLeft(guide.rectTransform, 260, 100, 1400, 50);

            // 입력해야 할 6자리 (한 글자씩 띄워서 보여 준다)
            var spaced = string.Join(" ", System.Array.ConvertAll(securityNumber.ToCharArray(), c => c.ToString()));
            var number = UIKit.Label(screenLayer, spaced, 90, Ink);
            UIKit.PlaceTopLeft(number.rectTransform, 360, 150, 1200, 110);

            securityProgress = UIKit.Label(screenLayer, "", 44, Accent);
            UIKit.PlaceTopLeft(securityProgress.rectTransform, 360, 265, 1200, 60);

            // 10 x 10 키패드
            keypadTexts = new Text[KeypadSize];
            for (int i = 0; i < KeypadSize; i++)
            {
                int index = i;
                var key = UIKit.MakeButton(screenLayer, "0", 38, Color.white, Ink, () => OnKeypadPressed(index));
                AddOutline(key.gameObject);
                UIKit.PlaceTopLeft((RectTransform)key.transform, 460 + (i % 10) * 100, 345 + (i / 10) * 68, 92, 62);
                keypadTexts[i] = key.GetComponentInChildren<Text>();
            }

            RefreshSecurity();
            ShuffleKeypad();
        }

        void RefreshSecurity()
        {
            var shown = new System.Text.StringBuilder();
            for (int i = 0; i < SecurityLength; i++)
            {
                shown.Append(i < securityIndex ? "*" : "_");
                if (i < SecurityLength - 1) shown.Append(' ');
            }
            securityProgress.text = shown.ToString();
        }

        /// <summary>지금 눌러야 할 숫자를 딱 한 칸에만 넣고, 나머지 99칸은 전부 다른 숫자로 채운다.</summary>
        void ShuffleKeypad()
        {
            int needed = securityNumber[securityIndex] - '0';
            int winner = Random.Range(0, KeypadSize);

            for (int i = 0; i < KeypadSize; i++)
            {
                int value;
                if (i == winner)
                {
                    value = needed;
                }
                else
                {
                    do { value = Random.Range(0, 10); } while (value == needed);
                }

                keypadValues[i] = value;
                keypadTexts[i].text = value.ToString();
            }
        }

        void OnKeypadPressed(int index)
        {
            int needed = securityNumber[securityIndex] - '0';

            if (keypadValues[index] != needed)
            {
                // 틀린 칸을 누르면 처음부터 다시
                ShowNotice("잘못 누르셨습니다.\n처음부터 다시 입력해주세요.", () =>
                {
                    securityIndex = 0;
                    RefreshSecurity();
                    ShuffleKeypad();
                });
                return;
            }

            securityIndex++;
            RefreshSecurity();

            if (securityIndex >= SecurityLength)
            {
                ShowNotice("보안 인증이 완료되었습니다.\n로그인이 완료되었습니다.", ShowServerSelect);
                return;
            }

            ShuffleKeypad();     // 누를 때마다 배치가 새로 섞인다
        }

        // ---------------------------------------------------------------- 설문조사

        enum SurveyKind { Radio, Check, Number, FreeText }

        class SurveyQuestion
        {
            public int Id;
            public SurveyKind Kind;
            public string Title;
            public string Hint;
            public string[] Options;
            public int FollowMin;               // 어떤 답을 골라도 이유를 이만큼 이상 쓰게 한다 (0이면 없음)
            public string FollowTemplate;

            public int Selected = -1;           // 라디오/번호: 고른 칸 (번호는 점수 - 1)
            public bool[] Checked;              // 체크박스
            public Image[] Marks;               // 체크 표시
            public Image[] NumberBgs;
            public Text[] NumberTexts;
            public InputField Input;            // 주관식
            public InputField Follow;           // "이유를 쓰세요" 입력칸
            public GameObject FollowRoot;
            public Text FollowLabel;
        }

        List<SurveyQuestion> surveyQuestions;

        static readonly string[] SurveyBannedWords = { "짜증", "싫", "별로", "최악", "못", "나쁜", "망" };

        static List<SurveyQuestion> CreateSurveyQuestions()
        {
            return new List<SurveyQuestion>
            {
                new SurveyQuestion
                {
                    Id = 1, Kind = SurveyKind.Radio, Title = "1. 게임에 만족하십니까?", Hint = "하나만 선택해주세요.",
                    Options = new[] { "만족", "보통", "불만족" },
                    FollowMin = 100, FollowTemplate = "'{0}'을(를) 선택하신 이유를 100자 이상 작성해주세요.",
                },
                new SurveyQuestion
                {
                    Id = 2, Kind = SurveyKind.Check, Title = "2. 마음에 드는 점을 모두 고르세요.", Hint = "3개 이상 선택해주세요.",
                    Options = new[] { "그래픽", "사운드", "확인창", "이용약관", "개인정보 동의", "로그인 과정", "캡차", "서버 선택", "광고", "없음" },
                },
                new SurveyQuestion
                {
                    Id = 3, Kind = SurveyKind.Number, Title = "3. 이 게임에 점수를 주신다면?", Hint = "1점(낮음) ~ 5점(높음)",
                    Options = new[] { "1", "2", "3", "4", "5" },
                    FollowMin = 50, FollowTemplate = "{0}점을 주신 이유를 50자 이상 작성해주세요.",
                },
                new SurveyQuestion
                {
                    Id = 4, Kind = SurveyKind.Check, Title = "4. 개선되었으면 하는 점을 고르세요.", Hint = "정확히 2개를 선택해주세요.",
                    Options = new[] { "확인창 개수", "약관 길이", "비밀번호 규칙", "캡차", "서버 찾기", "광고 길이", "마우스 감도", "없음" },
                },
                new SurveyQuestion
                {
                    Id = 5, Kind = SurveyKind.FreeText, Title = "5. 개발자에게 하고 싶은 말을 적어주세요.",
                    Hint = "50자 이상, 부정적인 표현은 사용할 수 없습니다.",
                },
                new SurveyQuestion
                {
                    Id = 6, Kind = SurveyKind.Radio, Title = "6. 이 설문조사는 만족스러우셨습니까?", Hint = "하나만 선택해주세요.",
                    Options = new[] { "예", "아니오" },
                    FollowMin = 100, FollowTemplate = "'{0}'를 선택하신 이유를 100자 이상 작성해주세요.",
                },
                new SurveyQuestion
                {
                    Id = 7, Kind = SurveyKind.Check, Title = "7. 동의 항목", Hint = "[필수]",
                    Options = new[] { "[필수] 위 답변을 개발자가 마음대로 수정하고 이용하는 데 동의합니다." },
                },
            };
        }

        /// <summary>
        /// 광고 뒤의 설문조사. 체크박스, 라디오, 번호, 주관식이 섞여 있고
        /// 어떤 답을 골라도 이유를 더 길게 쓰라고 한다. 제출하면 맨 위 문항부터 하나씩만 문제를 알려 준다.
        /// </summary>
        void ShowSurvey()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "게임 만족도 조사", 60, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 25, 1200, 100);

            surveyQuestions = CreateSurveyQuestions();
            var content = BuildScrollArea(360, 140, 1200, 720, surveyScrollSensitivity);
            foreach (var q in surveyQuestions) BuildSurveyQuestion(content, q);

            var submit = UIKit.MakeButton(screenLayer, "제출", 52, Accent, Color.white, OnSurveySubmit);
            UIKit.PlaceTopLeft((RectTransform)submit.transform, 700, 890, 520, 120);
        }

        static Text AddLabelRow(Transform parent, string text, int size, Color color, float height,
                                TextAnchor align = TextAnchor.MiddleLeft)
        {
            var label = UIKit.Label(parent, text, size, color, align);
            var element = label.gameObject.AddComponent<LayoutElement>();
            element.preferredHeight = height;
            return label;
        }

        static void SetupVerticalGroup(VerticalLayoutGroup group, float spacing)
        {
            group.spacing = spacing;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
        }

        /// <summary>여러 줄 입력칸 + 글자 수 표시</summary>
        static InputField AddSurveyTextBox(Transform parent, string placeholder, float height)
        {
            var input = UIKit.MakeMultilineInput(parent, placeholder, 34);
            var element = input.gameObject.AddComponent<LayoutElement>();
            element.preferredHeight = height;

            var counter = AddLabelRow(parent, "0자", 30, Sub, 40, TextAnchor.MiddleRight);
            input.onValueChanged.AddListener(value => counter.text = value.Length + "자");
            return input;
        }

        void BuildSurveyQuestion(RectTransform content, SurveyQuestion q)
        {
            var block = UIKit.NewRect("Question " + q.Id, content);
            var group = block.gameObject.AddComponent<VerticalLayoutGroup>();
            SetupVerticalGroup(group, 8);
            group.padding = new RectOffset(0, 0, 0, 36);

            AddLabelRow(block, "<b>" + q.Title + "</b>", 40, Ink, 56);
            if (!string.IsNullOrEmpty(q.Hint)) AddLabelRow(block, q.Hint, 30, Sub, 44);

            switch (q.Kind)
            {
                case SurveyKind.Radio:
                case SurveyKind.Check:
                    q.Checked = new bool[q.Options.Length];
                    q.Marks = new Image[q.Options.Length];
                    for (int i = 0; i < q.Options.Length; i++)
                    {
                        int index = i;
                        var row = UIKit.NewRect("Option", block);
                        var element = row.gameObject.AddComponent<LayoutElement>();
                        element.preferredHeight = q.Options[i].Length > 26 ? 100 : 80;
                        q.Marks[i] = BuildCheckRow(row, q.Options[i], () => OnSurveyOption(q, index));
                    }
                    break;

                case SurveyKind.Number:
                {
                    var row = UIKit.NewRect("Numbers", block);
                    var rowElement = row.gameObject.AddComponent<LayoutElement>();
                    rowElement.preferredHeight = 80;
                    var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                    layout.spacing = 16;
                    layout.childAlignment = TextAnchor.MiddleLeft;
                    layout.childControlWidth = true;
                    layout.childControlHeight = true;
                    layout.childForceExpandWidth = false;
                    layout.childForceExpandHeight = false;

                    q.NumberBgs = new Image[q.Options.Length];
                    q.NumberTexts = new Text[q.Options.Length];
                    for (int i = 0; i < q.Options.Length; i++)
                    {
                        int score = i + 1;
                        var button = UIKit.MakeButton(row, score.ToString(), 38, Color.white, Ink, () => OnSurveyNumber(q, score));
                        AddOutline(button.gameObject);
                        var element = button.gameObject.AddComponent<LayoutElement>();
                        element.preferredWidth = 90;
                        element.preferredHeight = 70;
                        q.NumberBgs[i] = (Image)button.targetGraphic;
                        q.NumberTexts[i] = button.GetComponentInChildren<Text>();
                    }
                    break;
                }

                case SurveyKind.FreeText:
                    q.Input = AddSurveyTextBox(block, "여기에 입력하세요", 200);
                    break;
            }

            // 어떤 답을 골라도 나타나는 "이유를 더 길게 쓰세요"
            if (q.FollowMin > 0)
            {
                var follow = UIKit.NewRect("FollowUp", block);
                var followGroup = follow.gameObject.AddComponent<VerticalLayoutGroup>();
                SetupVerticalGroup(followGroup, 6);
                followGroup.padding = new RectOffset(24, 0, 10, 0);

                q.FollowLabel = AddLabelRow(follow, "", 32, Ink, 50);
                q.Follow = AddSurveyTextBox(follow, "여기에 입력하세요", 220);
                q.FollowRoot = follow.gameObject;
                q.FollowRoot.SetActive(false);
            }
        }

        void OnSurveyOption(SurveyQuestion q, int index)
        {
            if (q.Kind == SurveyKind.Radio)
            {
                q.Selected = index;
                for (int i = 0; i < q.Marks.Length; i++) q.Marks[i].gameObject.SetActive(i == index);
                ShowSurveyFollowUp(q, q.Options[index]);
            }
            else
            {
                q.Checked[index] = !q.Checked[index];
                q.Marks[index].gameObject.SetActive(q.Checked[index]);
            }
        }

        void OnSurveyNumber(SurveyQuestion q, int score)
        {
            q.Selected = score - 1;
            for (int i = 0; i < q.NumberBgs.Length; i++)
            {
                bool on = i == q.Selected;
                q.NumberBgs[i].color = on ? Accent : Color.white;
                q.NumberTexts[i].color = on ? Color.white : Ink;
            }
            ShowSurveyFollowUp(q, score.ToString());
        }

        static void ShowSurveyFollowUp(SurveyQuestion q, string answer)
        {
            if (q.FollowRoot == null) return;
            q.FollowRoot.SetActive(true);
            q.FollowLabel.text = "[필수] " + string.Format(q.FollowTemplate, answer);
        }

        static bool SurveyHas(SurveyQuestion q, string option)
        {
            for (int i = 0; i < q.Options.Length; i++)
                if (q.Options[i] == option && q.Checked[i]) return true;
            return false;
        }

        static int SurveyCheckedCount(SurveyQuestion q)
        {
            int count = 0;
            for (int i = 0; i < q.Checked.Length; i++) if (q.Checked[i]) count++;
            return count;
        }

        void OnSurveySubmit()
        {
            string problem = ValidateSurvey();
            if (problem != null)
            {
                ShowNotice(problem);
                return;
            }

            ShowNotice("설문 제출이 완료되었습니다.\n(답변이 너무 길어 일부만 저장되었습니다)", ShowFinalCountdown);
        }

        /// <summary>맨 위 문항부터 보면서, 처음 걸린 문제 하나만 알려 준다. (입력한 답은 지우지 않는다)</summary>
        string ValidateSurvey()
        {
            foreach (var q in surveyQuestions)
            {
                switch (q.Kind)
                {
                    case SurveyKind.Radio:
                    case SurveyKind.Number:
                    {
                        if (q.Selected < 0) return q.Id + "번 문항에 답해주세요.";
                        if (q.FollowMin > 0)
                        {
                            int length = q.Follow.text.Length;
                            if (length < q.FollowMin)
                                return q.Id + "번 문항: 이유를 " + q.FollowMin + "자 이상 입력해주세요. (현재 " + length + "자)";
                        }
                        break;
                    }

                    case SurveyKind.Check:
                    {
                        int count = SurveyCheckedCount(q);
                        if (q.Id == 2)
                        {
                            if (count < 3) return "2번 문항: 3개 이상 선택해주세요. (현재 " + count + "개)";
                            if (SurveyHas(q, "없음") && count > 1) return "2번 문항: '없음'은 다른 항목과 함께 선택할 수 없습니다.";
                            if (SurveyHas(q, "광고")) return "2번 문항: '광고'는 마음에 드는 점으로 선택할 수 없습니다.";
                        }
                        else if (q.Id == 4)
                        {
                            if (count != 2) return "4번 문항: 정확히 2개를 선택해주세요. (현재 " + count + "개)";
                            if (SurveyHas(q, "없음")) return "4번 문항: '없음'은 선택할 수 없습니다.";
                        }
                        else if (q.Id == 7)
                        {
                            if (count < 1) return "필수 항목에 모두 동의해주세요.";
                        }
                        break;
                    }

                    case SurveyKind.FreeText:
                    {
                        string value = q.Input.text;
                        if (value.Length < 50)
                            return q.Id + "번 문항: 50자 이상 입력해주세요. (현재 " + value.Length + "자)";
                        foreach (var word in SurveyBannedWords)
                        {
                            if (value.Contains(word))
                                return q.Id + "번 문항: 부정적인 표현은 사용할 수 없습니다. ('" + word + "' 포함)";
                        }
                        break;
                    }
                }
            }
            return null;
        }

        // ---------------------------------------------------------------- 광고

        /// <summary>
        /// 광고 2개를 연달아 보여 준다. 건너뛸 수 있는 것처럼 보이지만 끝까지 봐야 한다.
        ///  1번(60초): 오른쪽 아래 "30초 남음" → 0이 되면 "광고 다시보기"(누르면 1번 처음부터). 끝까지 보면 바로 2번.
        ///  2번(45초): "20초 남음" → 0이 되면 "광고 건너뛰기"처럼 보이지만, 마우스가 그 주변에 가는 순간
        ///             "광고 다시보기"로 바뀐다. 누르면 1번 광고 맨 앞으로. 그래서 1분 45초를 다 봐야 한다.
        /// </summary>
        void ShowAds()
        {
            CloseModal();
            PlayMusic("ad_annoying");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            adLayouts = new[] { BuildProAd(), BuildPuzzleAd() };

            // 왼쪽 위 "광고" 표시
            var tagBg = UIKit.Panel(screenLayer, "AdTag", new Color(0f, 0f, 0f, 0.6f));
            tagBg.raycastTarget = false;
            UIKit.PlaceTopLeft(tagBg.rectTransform, 40, 40, 120, 60);
            var tag = UIKit.Label(tagBg.transform, "광고", 34, Color.white);
            UIKit.Stretch(tag.rectTransform);

            // 맨 아래 진행 바
            var barBg = UIKit.Panel(screenLayer, "AdProgress", new Color(1f, 1f, 1f, 0.25f));
            barBg.raycastTarget = false;
            UIKit.PlaceTopLeft(barBg.rectTransform, 0, 1068, 1920, 12);
            var barFill = UIKit.Panel(barBg.transform, "Fill", new Color(1f, 0.85f, 0.1f));
            barFill.raycastTarget = false;
            adProgressFill = barFill.rectTransform;
            adProgressFill.anchorMin = Vector2.zero;
            adProgressFill.anchorMax = new Vector2(0f, 1f);
            adProgressFill.offsetMin = Vector2.zero;
            adProgressFill.offsetMax = Vector2.zero;

            // 오른쪽 아래 건너뛰기 버튼. 버튼의 부모(투명한 영역)가 "주변"이다.
            // 버튼이 영역의 자식이라서, 영역에 들어간 채 버튼 위로 가도 "벗어남"으로 치지 않는다.
            var zone = UIKit.Panel(screenLayer, "AdSkipZone", new Color(0f, 0f, 0f, 0f));
            zone.raycastTarget = true;
            UIKit.PlaceTopLeft(zone.rectTransform, 1280, 780, 640, 300);

            var trigger = zone.gameObject.AddComponent<EventTrigger>();
            AddTrigger(trigger, EventTriggerType.PointerEnter, () => adSkipHovered = true);
            AddTrigger(trigger, EventTriggerType.PointerExit, () => adSkipHovered = false);

            var skipButton = UIKit.MakeButton(zone.transform, "", 40, new Color(0.08f, 0.08f, 0.1f, 0.8f), Color.white, OnAdSkipClicked);
            UIKit.Place((RectTransform)skipButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                        new Vector2(-60f, 70f), new Vector2(380f, 100f));
            adSkipText = skipButton.GetComponentInChildren<Text>();

            adSkipHovered = false;
            adActive = true;
            StartAd(0);
        }

        static void AddTrigger(EventTrigger trigger, EventTriggerType type, System.Action action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => action());
            trigger.triggers.Add(entry);
        }

        void StartAd(int index)
        {
            adIndex = index;
            adElapsed = 0f;
            for (int i = 0; i < adLayouts.Length; i++)
                adLayouts[i].Root.gameObject.SetActive(i == index);
        }

        void FinishAds()
        {
            adActive = false;
            ShowSurvey();          // 광고가 끝나면 설문조사
        }

        void UpdateAd()
        {
            adElapsed += Time.unscaledDeltaTime;
            float duration = adIndex == 0 ? adOneSeconds : adTwoSeconds;

            if (adElapsed >= duration)
            {
                if (adIndex == 0) StartAd(1);      // 1분짜리를 끝까지 보면 바로 다음 광고
                else FinishAds();                   // 45초짜리까지 끝나면 광고 끝
                return;
            }

            AnimateAd(adLayouts[adIndex], adElapsed);
            adProgressFill.anchorMax = new Vector2(adElapsed / duration, 1f);
            UpdateAdSkipButton();
        }

        AdSkipState GetAdSkipState()
        {
            if (adIndex == 0)
                return adElapsed < adOneReplayAt ? AdSkipState.Countdown : AdSkipState.Replay;

            if (adElapsed < adTwoSkipAt) return AdSkipState.Countdown;

            // 진짜로 건너뛰는 일은 없다: 마우스가 주변에 가는 순간 "다시보기"로 바뀐다
            return adSkipHovered ? AdSkipState.Replay : AdSkipState.Skip;
        }

        void UpdateAdSkipButton()
        {
            switch (GetAdSkipState())
            {
                case AdSkipState.Countdown:
                    float limit = adIndex == 0 ? adOneReplayAt : adTwoSkipAt;
                    int remaining = Mathf.Max(1, Mathf.CeilToInt(limit - adElapsed));
                    adSkipText.text = remaining + "초 남음";
                    adSkipText.color = new Color(0.75f, 0.75f, 0.78f);
                    break;
                case AdSkipState.Skip:
                    adSkipText.text = "광고 건너뛰기";
                    adSkipText.color = Color.white;
                    break;
                default:
                    // 건너뛰기와 똑같이 생겼지만 글씨만 다르다
                    adSkipText.text = "광고 다시보기";
                    adSkipText.color = Color.white;
                    break;
            }
        }

        void OnAdSkipClicked()
        {
            switch (GetAdSkipState())
            {
                case AdSkipState.Countdown:
                    return;
                case AdSkipState.Skip:
                    FinishAds();       // 사실상 도달할 수 없다 (누르려면 먼저 마우스가 주변에 와야 한다)
                    return;
                default:
                    StartAd(0);        // 1번 광고든 2번 광고든, 1분짜리 맨 앞 광고부터 다시
                    return;
            }
        }

        /// <summary>색이 도는 배경, 커졌다 작아지는 글씨, 깜빡이는 글씨, 흘러가는 글씨.</summary>
        void AnimateAd(AdLayout ad, float t)
        {
            ad.Bg.color = Color.HSVToRGB((ad.Hue + t * 0.12f) % 1f, 0.75f, 0.85f);

            float pulse = 1f + 0.08f * Mathf.Sin(t * 7f);
            foreach (var rt in ad.Pulses) rt.localScale = new Vector3(pulse, pulse, 1f);

            bool blinkOn = (t * 1.5f) % 1f < 0.5f;
            foreach (var text in ad.Blinks) text.enabled = blinkOn;

            if (ad.Marquee != null)
            {
                float x = 1920f - (t * 260f) % (1920f + ad.MarqueeWidth);
                ad.Marquee.anchoredPosition = new Vector2(x, -ad.MarqueeY);
            }
        }

        /// <summary>왼쪽 위 기준 좌표가 아니라 "가운데" 좌표로 놓는다. (커졌다 작아져도 가운데에서 변한다)</summary>
        static void PlaceCentered(RectTransform rt, float centerX, float centerY, float width, float height)
        {
            UIKit.Place(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                        new Vector2(centerX, -centerY), new Vector2(width, height));
        }

        AdLayout BuildProAd()
        {
            var ad = new AdLayout { Hue = 0.72f };
            ad.Root = UIKit.NewRect("Ad_Pro", screenLayer);
            UIKit.Stretch(ad.Root);

            ad.Bg = UIKit.Panel(ad.Root, "Bg", Color.blue);
            ad.Bg.raycastTarget = false;
            UIKit.Stretch(ad.Bg.rectTransform);

            var title = UIKit.Label(ad.Root, "Only Puzzle PRO", 130, Color.white);
            PlaceCentered(title.rectTransform, 960, 250, 1700, 170);
            ad.Pulses.Add(title.rectTransform);

            var sub = UIKit.Label(ad.Root, "광고 제거", 100, new Color(1f, 0.9f, 0.35f));
            PlaceCentered(sub.rectTransform, 960, 420, 1700, 140);

            var price = UIKit.Label(ad.Root, "9,900원", 190, Color.white);
            PlaceCentered(price.rectTransform, 960, 610, 1700, 230);
            ad.Pulses.Add(price.rectTransform);

            var warn = UIKit.Label(ad.Root, "지금 안 사면 나중에 더 비쌉니다", 56, Color.white);
            PlaceCentered(warn.rectTransform, 960, 820, 1700, 90);
            ad.Blinks.Add(warn);

            return ad;
        }

        AdLayout BuildPuzzleAd()
        {
            var ad = new AdLayout { Hue = 0.38f };
            ad.Root = UIKit.NewRect("Ad_Puzzle", screenLayer);
            UIKit.Stretch(ad.Root);

            ad.Bg = UIKit.Panel(ad.Root, "Bg", Color.green);
            ad.Bg.raycastTarget = false;
            UIKit.Stretch(ad.Bg.rectTransform);

            var top = UIKit.Label(ad.Root, "클릭 한 번으로", 90, Color.white);
            PlaceCentered(top.rectTransform, 960, 260, 1700, 130);

            var big = UIKit.Label(ad.Root, "퍼즐 100개 해결!", 140, Color.white);
            PlaceCentered(big.rectTransform, 960, 470, 1800, 190);
            ad.Pulses.Add(big.rectTransform);

            // 오른쪽에서 왼쪽으로 흘러가는 글씨
            var marquee = UIKit.Label(ad.Root, "★ 지금 설치하면 전부 무료 ★  ★ 지금 설치하면 전부 무료 ★", 64, new Color(1f, 0.97f, 0.2f), TextAnchor.MiddleLeft);
            marquee.horizontalOverflow = HorizontalWrapMode.Overflow;
            ad.MarqueeY = 700f;
            ad.MarqueeWidth = 2200f;
            UIKit.Place(marquee.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 0.5f),
                        new Vector2(1920f, -ad.MarqueeY), new Vector2(ad.MarqueeWidth, 100f));
            ad.Marquee = marquee.rectTransform;

            return ad;
        }

        // ---------------------------------------------------------------- 로딩

        void ShowLoading()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "Only Puzzle", 120, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 250, 1200, 170);

            var sub = UIKit.Label(screenLayer, "게임을 불러오는 중입니다", 44, Sub);
            UIKit.PlaceTopLeft(sub.rectTransform, 360, 430, 1200, 80);

            var percent = UIKit.Label(screenLayer, "0%", 56, Ink);
            UIKit.PlaceTopLeft(percent.rectTransform, 660, 780, 600, 90);

            var barBg = UIKit.Panel(screenLayer, "LoadingBar", BarBg);
            UIKit.PlaceTopLeft(barBg.rectTransform, 360, 880, 1200, 44);

            var fill = UIKit.Panel(barBg.transform, "Fill", Accent);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;

            var status = UIKit.Label(screenLayer, "", 40, Sub);
            UIKit.PlaceTopLeft(status.rectTransform, 360, 950, 1200, 70);

            bool willFail = disconnectCount < loadingFailTimes;
            StartCoroutine(LoadingRoutine(fill.rectTransform, percent, status, willFail));
        }

        /// <summary>처음엔 빠르게 차다가 점점 느려져서 98%에서 멈추고, 지연 안내 6초 뒤 연결이 끊긴다.</summary>
        IEnumerator LoadingRoutine(RectTransform fill, Text percentText, Text statusText, bool willFail)
        {
            float cap = willFail ? 98f : 100f;
            float value = 0f;

            while (value < cap)
            {
                float speed = 45f * Mathf.Pow(1f - value / cap, 2f) + 0.7f;   // 퍼센트/초
                value = Mathf.Min(cap, value + speed * Time.deltaTime);
                fill.anchorMax = new Vector2(value / 100f, 1f);
                percentText.text = Mathf.FloorToInt(value) + "%";
                yield return null;
            }

            if (!willFail)
            {
                yield return new WaitForSeconds(0.6f);
                ShowAds();                 // 로딩이 끝나면 광고 (1분 + 45초)
                yield break;
            }

            yield return new WaitForSeconds(1.5f);
            statusText.text = "네트워크 연결이 지연되고 있습니다...";

            yield return new WaitForSeconds(6f);
            StopMusic();                // 연결이 끊기는 순간 음악도 뚝
            ShowNotice("연결이 끊겼습니다.", () =>
            {
                nextMusicDelay = 2f;    // 2초 정적 뒤 메인 음악이 처음부터 다시
                disconnectCount++;      // 가입한 계정(registeredId/Pw)은 그대로 둔다
                ShowMainMenu();
            });
        }

        /// <summary>확인 버튼 하나짜리 알림창.</summary>
        void ShowNotice(string message, System.Action onOk = null)
        {
            UIKit.Clear(modalLayer);

            var blocker = UIKit.Panel(modalLayer, "Blocker", Dim);
            UIKit.Stretch(blocker.rectTransform);

            var box = UIKit.Panel(modalLayer, "Notice", Color.white);
            UIKit.Round(box);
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

        // ---------------------------------------------------------------- 마지막: 카운트다운 + 슬라이드 퍼즐

        // 슬라이드 퍼즐 상태
        int[] slideTiles;            // 칸마다 들어 있는 숫자 (0이 빈칸)
        Button[] slideButtons;       // 숫자(1~)별 버튼
        Text slideMoveText;
        RectTransform slideBoard;
        int slideMoves;
        bool slideSolved;

        /// <summary>퍼즐로 넘어가기 전에 5 4 3 2 1 을 크게 보여 준다.</summary>
        void ShowFinalCountdown()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var sub = UIKit.Label(screenLayer, "마지막 퍼즐이 곧 시작됩니다", 56, Sub);
            UIKit.PlaceTopLeft(sub.rectTransform, 360, 200, 1200, 100);

            var number = UIKit.Label(screenLayer, "5", 420, Ink);
            UIKit.PlaceTopLeft(number.rectTransform, 660, 340, 600, 520);

            StartCoroutine(FinalCountdownRoutine(number));
        }

        IEnumerator FinalCountdownRoutine(Text number)
        {
            for (int n = 5; n >= 1; n--)
            {
                if (number == null) yield break;     // 그 사이 화면이 바뀌었으면 그만둔다
                number.text = n.ToString();
                yield return new WaitForSeconds(1f);
            }

            if (number == null) yield break;
            ShowSlidePuzzle();
        }

        void ShowSlidePuzzle()
        {
            CloseModal();
            PlayMusic("waiting_bossa");
            UIKit.Clear(screenLayer);
            noticeButton = null;
            noticeLabel = null;
            termsScroll = null;

            int n = Mathf.Clamp(slidePuzzleSize, 2, 6);
            int total = n * n;

            // 정답 상태에서 빈칸을 무작위로 움직여 섞는다. (이렇게 하면 항상 풀 수 있다)
            slideTiles = new int[total];
            do
            {
                for (int i = 0; i < total - 1; i++) slideTiles[i] = i + 1;
                slideTiles[total - 1] = 0;

                int empty = total - 1;
                int prev = -1;
                var options = new int[4];
                for (int step = 0; step < total * 40; step++)
                {
                    int count = 0;
                    int r = empty / n, c = empty % n;
                    if (r > 0) options[count++] = empty - n;
                    if (r < n - 1) options[count++] = empty + n;
                    if (c > 0) options[count++] = empty - 1;
                    if (c < n - 1) options[count++] = empty + 1;

                    int pick;
                    do { pick = options[Random.Range(0, count)]; } while (pick == prev && count > 1);

                    slideTiles[empty] = slideTiles[pick];
                    slideTiles[pick] = 0;
                    prev = empty;
                    empty = pick;
                }
            } while (IsSlideSolved());

            slideMoves = 0;
            slideSolved = false;

            var bg = UIKit.Panel(screenLayer, "Background", Bg);
            UIKit.Stretch(bg.rectTransform);

            var title = UIKit.Label(screenLayer, "마지막 퍼즐", 72, Ink);
            UIKit.PlaceTopLeft(title.rectTransform, 360, 30, 1200, 110);

            const float boardSize = 780f;
            var boardBg = UIKit.Panel(screenLayer, "Board", BarBg);
            UIKit.Round(boardBg);
            slideBoard = boardBg.rectTransform;
            UIKit.PlaceTopLeft(slideBoard, (1920f - boardSize) / 2f, 160, boardSize, boardSize);

            slideButtons = new Button[total];
            float gap = 12f;
            float tile = (boardSize - gap * (n + 1)) / n;
            int fontSize = Mathf.RoundToInt(tile * 0.45f);
            for (int v = 1; v < total; v++)
            {
                int value = v;
                var btn = UIKit.MakeButton(slideBoard, v.ToString(), fontSize, Accent, Color.white,
                                           () => OnSlideTilePressed(value));
                UIKit.PlaceTopLeft((RectTransform)btn.transform, 0, 0, tile, tile);
                slideButtons[v] = btn;
            }

            slideMoveText = UIKit.Label(screenLayer, "", 48, Sub);
            UIKit.PlaceTopLeft(slideMoveText.rectTransform, 360, 960, 1200, 90);

            RefreshSlideBoard();
        }

        bool IsSlideSolved()
        {
            int total = slideTiles.Length;
            for (int i = 0; i < total - 1; i++)
                if (slideTiles[i] != i + 1) return false;
            return true;
        }

        void RefreshSlideBoard()
        {
            int n = Mathf.RoundToInt(Mathf.Sqrt(slideTiles.Length));
            const float boardSize = 780f;
            float gap = 12f;
            float tile = (boardSize - gap * (n + 1)) / n;

            for (int i = 0; i < slideTiles.Length; i++)
            {
                int v = slideTiles[i];
                if (v == 0) continue;
                int r = i / n, c = i % n;
                UIKit.PlaceTopLeft((RectTransform)slideButtons[v].transform,
                                   gap + c * (tile + gap), gap + r * (tile + gap), tile, tile);
            }

            slideMoveText.text = "움직인 횟수: " + slideMoves;
        }

        void OnSlideTilePressed(int value)
        {
            if (slideSolved) return;

            int n = Mathf.RoundToInt(Mathf.Sqrt(slideTiles.Length));
            int index = System.Array.IndexOf(slideTiles, value);
            int empty = System.Array.IndexOf(slideTiles, 0);

            int dr = Mathf.Abs(index / n - empty / n);
            int dc = Mathf.Abs(index % n - empty % n);
            if (dr + dc != 1) return;                 // 빈칸 바로 옆 칸만 움직인다

            slideTiles[empty] = value;
            slideTiles[index] = 0;
            slideMoves++;
            RefreshSlideBoard();

            if (IsSlideSolved())
            {
                slideSolved = true;
                StartCoroutine(SlideCleared());
            }
        }

        IEnumerator SlideCleared()
        {
            yield return new WaitForSeconds(0.5f);
            ShowNotice("퍼즐 완료!\n" + slideMoves + "번 만에 맞췄습니다.", ShowMainMenu);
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
            UIKit.Round(box);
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

        // ---------------------------------------------------------------- 설정 (볼륨, 마우스 감도)

        /// <summary>"- [바] +" 한 줄. 누를 때마다 값이 1씩 바뀌고 - / + 버튼의 위치가 서로 바뀐다.</summary>
        class StepControl
        {
            public string Name;
            public int Value, Min, Max;
            public int[] Levels;                // 있으면 1씩이 아니라 이 단계들을 따라 움직인다 (Value는 실제 값)
            public float LabelTop, RowTop;      // 설정 상자 위쪽에서 떨어진 거리
            public System.Action<int> OnChanged;

            public Text ValueText;
            public RectTransform Fill;
            public Button Down, Up;
            public bool Swapped;
        }

        void OpenSettings()
        {
            UIKit.Clear(modalLayer);

            var blocker = UIKit.Panel(modalLayer, "Blocker", Dim);
            UIKit.Stretch(blocker.rectTransform);

            var box = UIKit.Panel(modalLayer, "Settings", Color.white);
            UIKit.Round(box);
            UIKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                        Vector2.zero, new Vector2(1200, 900));

            var title = UIKit.Label(box.transform, "설정", 64, Ink);
            UIKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                        new Vector2(0, -30), new Vector2(600, 100));

            var volumeControl = new StepControl
            {
                Name = "볼륨", Value = volume, Min = 0, Max = 100, LabelTop = 140, RowTop = 215,
                OnChanged = v =>
                {
                    volume = v;
                    PlayerPrefs.SetInt(VolumeKey, v);
                    ApplyVolume();
                },
            };

            var mouseControl = new StepControl
            {
                Name = "마우스 감도", Value = mouseSensitivity, Min = MouseSensitivityAtStart, Max = 100,
                Levels = MouseSensitivityLevels,
                LabelTop = 390, RowTop = 465,
                OnChanged = v => mouseSensitivity = v,
            };

            BuildStepControl(box.transform, volumeControl);
            BuildStepControl(box.transform, mouseControl);

            var close = UIKit.MakeButton(box.transform, "닫기", 44, Accent, Color.white, CloseModal);
            UIKit.Place((RectTransform)close.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(-220, 40), new Vector2(360, 110));

            var quit = UIKit.MakeButton(box.transform, "게임 나가기", 44, Accent, Color.white, QuitGame);
            UIKit.Place((RectTransform)quit.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                        new Vector2(220, 40), new Vector2(360, 110));
        }

        static void QuitGame()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void BuildStepControl(Transform parent, StepControl c)
        {
            var top = new Vector2(0.5f, 1f);

            c.ValueText = UIKit.Label(parent, "", 48, Ink);
            UIKit.Place(c.ValueText.rectTransform, top, top, new Vector2(0, -c.LabelTop), new Vector2(900, 70));

            // 바 (보여주기만 하는 UI, 드래그 불가)
            var barBg = UIKit.Panel(parent, c.Name + " Bar", BarBg);
            UIKit.Place(barBg.rectTransform, top, top, new Vector2(0, -(c.RowTop + 43)), new Vector2(720, 44));

            var fill = UIKit.Panel(barBg.transform, "Fill", Accent);
            c.Fill = fill.rectTransform;
            c.Fill.anchorMin = Vector2.zero;
            c.Fill.anchorMax = Vector2.one;
            c.Fill.offsetMin = Vector2.zero;
            c.Fill.offsetMax = Vector2.zero;

            // - / + 버튼 (양 끝에 있고, 누를 때마다 위치가 서로 바뀐다)
            c.Down = UIKit.MakeButton(parent, "-", 80, Accent, Color.white, () => OnStepClicked(c, -1));
            c.Up = UIKit.MakeButton(parent, "+", 80, Accent, Color.white, () => OnStepClicked(c, +1));
            c.Swapped = false;

            LayoutStepButtons(c);
            RefreshStep(c);
        }

        void OnStepClicked(StepControl c, int delta)
        {
            if (c.Levels != null)
            {
                int index = System.Array.IndexOf(c.Levels, c.Value);
                if (index < 0) index = 0;
                index = Mathf.Clamp(index + delta, 0, c.Levels.Length - 1);
                c.Value = c.Levels[index];
            }
            else
            {
                c.Value = Mathf.Clamp(c.Value + delta, c.Min, c.Max);
            }
            if (c.OnChanged != null) c.OnChanged(c.Value);
            RefreshStep(c);

            // 누를 때마다 두 버튼의 위치가 바뀐다
            c.Swapped = !c.Swapped;
            LayoutStepButtons(c);
        }

        void LayoutStepButtons(StepControl c)
        {
            var top = new Vector2(0.5f, 1f);
            // 설정 상자(가로 1200) 양 끝에 최대한 멀리 떨어뜨려 둔다
            float downX = c.Swapped ? 485f : -485f;
            float upX = -downX;

            UIKit.Place((RectTransform)c.Down.transform, top, top, new Vector2(downX, -c.RowTop), new Vector2(130, 130));
            UIKit.Place((RectTransform)c.Up.transform, top, top, new Vector2(upX, -c.RowTop), new Vector2(130, 130));
        }

        void RefreshStep(StepControl c)
        {
            int shown = c.Value, shownMax = c.Max;
            if (c.Levels != null)
            {
                shown = Mathf.Max(0, System.Array.IndexOf(c.Levels, c.Value));   // 단계 번호로 표기
                shownMax = c.Levels.Length - 1;
            }
            c.ValueText.text = $"{c.Name}  {shown} / {shownMax}";
            c.Fill.anchorMax = new Vector2(shown / (float)shownMax, 1f);
        }

        void ApplyVolume()
        {
            AudioListener.volume = volume / 100f;
        }
    }
}
