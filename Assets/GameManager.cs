using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject statusTextObject;
    public FrameUI[] frames; 
    public GameObject powerBarObject; 

    [Header("Result UI References")]
    public GameObject resultPanel;      
    public GameObject selectionArea;    // "등록하시겠습니까?" + 예/아니오 버튼 부모
    public GameObject inputArea;        // 이름 입력창 + 확인 버튼 부모
    public TMP_Text questionText;       
    public TMP_Text finalScoreText;     
    public TMP_InputField nameInputField; 

    private TMP_Text statusText;
    private PinStateChecker[] allPins;
    private int totalScore = 0, currentFrame = 1, throwCount = 0, fallenBefore = 0;
    private bool isGameOver = false;

    [System.Serializable]
    public struct FrameUI { 
        public GameObject frameRoot; 
        public TMP_Text throwText; 
        public TMP_Text totalText; 
    }

    void Start()
    {
        // 1. 컴포넌트 및 기본 UI 초기화
        if (statusTextObject != null) statusText = statusTextObject.GetComponent<TMP_Text>();
        
        // 씬에 있는 모든 PinStateChecker를 찾습니다.
        allPins = Object.FindObjectsByType<PinStateChecker>(FindObjectsSortMode.None);
        
        if (powerBarObject != null) powerBarObject.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);

        // 2. 개발자 설정 판 수(MaxFrame) 적용
        int maxFrame = PlayerPrefs.GetInt("MaxFrame", 9);

        for (int i = 0; i < frames.Length; i++) {
            if (i < maxFrame) {
                if (frames[i].frameRoot != null) frames[i].frameRoot.SetActive(true);
                frames[i].throwText.text = "";
                frames[i].totalText.text = "";
            } else {
                if (frames[i].frameRoot != null) frames[i].frameRoot.SetActive(false);
            }
        }
        
        UpdateStatus("게임 시작!");
    }

    // 공이 바닥 리셋 구역에 닿았을 때 호출되는 핵심 함수
    public void OnBallReset()
    {
        if (isGameOver) return;

        throwCount++;
        int currentFallen = 0;
        foreach (var pin in allPins) if (pin.IsFallen()) currentFallen++;

        int newlyFallen = currentFallen - fallenBefore;
        totalScore += newlyFallen;
        frames[currentFrame - 1].totalText.text = totalScore.ToString();

        if (throwCount == 1)
        {
            if (currentFallen == 10) {
                totalScore += 10; 
                frames[currentFrame - 1].throwText.text = "X";
                UpdateStatus("STRIKE!"); 
                Invoke("NextFrame", 2f);
            } else {
                fallenBefore = currentFallen; 
                frames[currentFrame - 1].throwText.text = newlyFallen.ToString();
                UpdateStatus($"{currentFrame}프레임 - 2구");
                
                // 쓰러진 핀들을 화면에서 제거
                foreach (var pin in allPins) pin.ClearPin();
            }
        }
        else {
            if (currentFallen == 10) { 
                totalScore += 5; 
                frames[currentFrame - 1].throwText.text += " /"; 
                UpdateStatus("SPARE!"); 
            } else { 
                frames[currentFrame - 1].throwText.text += $" | {newlyFallen}"; 
                UpdateStatus($"{newlyFallen}핀 획득"); 
            }
            Invoke("NextFrame", 2f);
        }
    }

    void NextFrame()
    {
        currentFrame++;
        int maxFrame = PlayerPrefs.GetInt("MaxFrame", 9);

        if (currentFrame > maxFrame) {
            isGameOver = true; 
            ShowResult(); 
            return;
        }

        throwCount = 0; 
        fallenBefore = 0;
        
        // 모든 핀을 원래 위치로 리셋
        foreach (var pin in allPins) pin.ResetPin();
        UpdateStatus($"{currentFrame}프레임 시작");
    }

    void ShowResult()
    {
        UpdateStatus("게임 종료!");
        if (resultPanel != null) {
            resultPanel.SetActive(true);
            
            if (selectionArea != null) selectionArea.SetActive(true);
            if (inputArea != null) inputArea.SetActive(false);

            if (questionText != null) questionText.text = "리더보드에 등록하시겠습니까?";
            finalScoreText.text = "최종 점수: " + totalScore;
        }
    }

    public void OnClickYes()
    {
        if (selectionArea != null) selectionArea.SetActive(false);
        if (inputArea != null) inputArea.SetActive(true);
    }

    public void JustGoToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void SaveRankingAndGoToTitle()
    {
        string newName = string.IsNullOrEmpty(nameInputField.text) ? "익명" : nameInputField.text;
        List<PlayerRankData> records = new List<PlayerRankData>();
        
        for (int i = 1; i <= 7; i++) {
            records.Add(new PlayerRankData { 
                name = PlayerPrefs.GetString($"RankName{i}", "---"), 
                score = PlayerPrefs.GetInt($"RankScore{i}", 0) 
            });
        }

        records.Add(new PlayerRankData { name = newName, score = totalScore });
        records.Sort((a, b) => b.score.CompareTo(a.score));

        for (int i = 1; i <= 7; i++) {
            PlayerPrefs.SetString($"RankName{i}", records[i-1].name);
            PlayerPrefs.SetInt($"RankScore{i}", records[i-1].score);
        }
        PlayerPrefs.Save();
        SceneManager.LoadScene("TitleScene");
    }

    void UpdateStatus(string msg) { if(statusText != null) statusText.text = msg; }
}

[System.Serializable]
public class PlayerRankData 
{ 
    public string name; 
    public int score; 
}