using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DevSceneManager : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_InputField frameInput;       // 프레임 설정 칸
    public TMP_InputField newPasswordInput; // 비밀번호 변경 칸 (추가됨)

    // 1. [설정 완료 및 돌아가기] 버튼에 연결
    public void SaveAndGoBack()
    {
        // --- 프레임 저장 로직 ---
        if (!string.IsNullOrEmpty(frameInput.text))
        {
            if (int.TryParse(frameInput.text, out int f))
            {
                PlayerPrefs.SetInt("MaxFrame", f);
                Debug.Log($"프레임이 {f}로 설정되었습니다.");
            }
        }

        // --- 비밀번호 변경 로직 (추가됨) ---
        if (!string.IsNullOrEmpty(newPasswordInput.text))
        {
            // "DevPassword"라는 키로 새로운 비밀번호를 저장합니다.
            PlayerPrefs.SetString("DevPassword", newPasswordInput.text);
            Debug.Log($"비밀번호가 {newPasswordInput.text}로 변경되었습니다.");
        }

        // 모든 설정 저장 후 타이틀로 이동
        PlayerPrefs.Save();
        SceneManager.LoadScene("TitleScene");
    }

    // 2. [기본값(9)으로 초기화] 버튼에 연결
    public void ResetToDefault()
    {
        PlayerPrefs.SetInt("MaxFrame", 9);
        PlayerPrefs.Save();

        if (frameInput != null) frameInput.text = "9";
        Debug.Log("프레임이 기본값(9)으로 초기화되었습니다.");
    }

    // 3. [리더보드 초기화] 버튼에 연결
    public void ResetLeaderboard()
    {
        for (int i = 1; i <= 7; i++)
        {
            PlayerPrefs.DeleteKey($"RankName{i}");
            PlayerPrefs.DeleteKey($"RankScore{i}");
        }
        PlayerPrefs.Save();
        Debug.Log("모든 리더보드 데이터가 삭제되었습니다.");
    }
}