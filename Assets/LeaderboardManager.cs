using UnityEngine;
using TMPro;
using UnityEngine.UI; // Image 컴포넌트를 제어하기 위해 추가
using UnityEngine.SceneManagement;

public class LeaderboardManager : MonoBehaviour
{
    [Header("UI References (7개씩 연결)")]
    public TMP_Text[] nameTexts;  
    public TMP_Text[] scoreTexts; 
    public Image[] rankBackgrounds; // 👈 각 등수의 배경 이미지 배열 (7개)

    [Header("순위별 색상 설정")]
    public Color goldColor = new Color(1f, 0.84f, 0f);   // 금색
    public Color silverColor = new Color(0.75f, 0.75f, 0.75f); // 은색
    public Color bronzeColor = new Color(0.8f, 0.5f, 0.2f);   // 동색
    public Color normalColor = Color.white;            // 나머지 기본색

    void Start()
    {
        DisplayLeaderboard();
    }

    void DisplayLeaderboard()
    {
        for (int i = 1; i <= 7; i++)
        {
            string playerName = PlayerPrefs.GetString($"RankName{i}", "---");
            int playerScore = PlayerPrefs.GetInt($"RankScore{i}", 0);

            // 1. 텍스트 업데이트
            if (i - 1 < nameTexts.Length) nameTexts[i - 1].text = $"{i}. {playerName}";
            if (i - 1 < scoreTexts.Length) scoreTexts[i - 1].text = playerScore.ToString();

            // 2. 배경색 변경 (1, 2, 3등 특별 대우)
            if (i - 1 < rankBackgrounds.Length && rankBackgrounds[i - 1] != null)
            {
                if (i == 1) rankBackgrounds[i - 1].color = goldColor;
                else if (i == 2) rankBackgrounds[i - 1].color = silverColor;
                else if (i == 3) rankBackgrounds[i - 1].color = bronzeColor;
                else rankBackgrounds[i - 1].color = normalColor;
            }
        }
    }

    public void GoToTitle() => SceneManager.LoadScene("TitleScene");
}