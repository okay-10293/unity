using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneManager : MonoBehaviour
{
    // 게임 시작 버튼에 연결하세요
    public void LoadGame()
    {
        // 씬 이름을 "Gamescene"으로 수정했습니다!
        SceneManager.LoadScene("GameScene"); 
    }

    // 순위표 버튼에 연결하세요
    public void LoadLeaderboard()
    {
        SceneManager.LoadScene("LeaderboardScene");
    }

    // (필요시) 시작 화면으로 돌아오기
    public void LoadTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
}