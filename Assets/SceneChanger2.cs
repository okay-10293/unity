using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // TMP 사용을 위해 추가

public class SimpleSceneLoader : MonoBehaviour
{
    [Header("Developer Access")]
    public GameObject passwordPanel;      // 비밀번호 입력용 UI 패널
    public TMP_InputField passwordInput;  // 비밀번호 입력창
    
    // 기본 비밀번호
    private string defaultPassword = "1234";
    // 마스터 비밀번호 (잊어버렸을 때 사용)
    private string masterPassword = "6524";

    private int clickCount = 0;

    void Start()
    {
        // 1. 게임 시작 시 'MaxFrame' 설정값이 아예 없다면 9로 초기화
        if (!PlayerPrefs.HasKey("MaxFrame"))
        {
            PlayerPrefs.SetInt("MaxFrame", 9);
            PlayerPrefs.Save();
        }

        // 패널은 시작할 때 꺼두기
        if (passwordPanel != null) passwordPanel.SetActive(false);
    }

    // [제목 텍스트] 버튼에 연결 (8번 클릭 시 비밀번호 창 띄우기)
    public void OnTitleClick()
    {
        clickCount++;
        if (clickCount >= 8)
        {
            clickCount = 0;
            OpenPasswordPanel();
        }
    }

    // 비밀번호 패널 열기
    void OpenPasswordPanel()
    {
        if (passwordPanel != null)
        {
            passwordPanel.SetActive(true);
            passwordInput.text = ""; // 이전 입력값 초기화
            passwordInput.ActivateInputField(); // 바로 타이핑 가능하게 포커스
        }
    }

    // [확인] 버튼에 연결할 함수
    public void CheckPassword()
    {
        // PlayerPrefs에서 변경된 비밀번호를 가져오고, 없으면 기본값 1234 사용
        string currentPassword = PlayerPrefs.GetString("DevPassword", defaultPassword);

        // 로직 수정: 입력값이 설정된 비밀번호와 같거나(||), 마스터 비밀번호와 같으면 통과
        if (passwordInput.text == currentPassword || passwordInput.text == masterPassword)
        {
            Debug.Log("비밀번호 일치: 설정 씬으로 이동합니다.");
            SceneManager.LoadScene("DevScene");
        }
        else
        {
            Debug.Log("비밀번호 불일치");
            passwordInput.text = ""; // 틀리면 초기화
        }
    }

    // [취소] 버튼에 연결 (패널 닫기)
    public void ClosePasswordPanel()
    {
        if (passwordPanel != null) passwordPanel.SetActive(false);
    }

    // 씬 이동용 공용 함수들
    public void LoadTitle() => SceneManager.LoadScene("TitleScene");
    public void LoadGame() => SceneManager.LoadScene("Gamescene");
    public void LoadLeaderboard() => SceneManager.LoadScene("LeaderboardScene");
}