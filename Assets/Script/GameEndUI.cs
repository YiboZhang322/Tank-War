using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameEndUI : MonoBehaviour
{
    public bool useBuildIndexOrder = true;
    public string nextSceneName = "DeskDefense-Hard";
    public GameObject StatrOver, NextLevel;
    public Text ScoreTxt;
    void UnpauseIfNeeded()
    {
        if (Time.timeScale == 0f) Time.timeScale = 1f;
    }
    private void OnEnable()
    {
        Time.timeScale = 0;
        if (SceneManager.GetActiveScene().name== "DeskDefense-Medium")
        {
            ScoreTxt.text = GameManager.Instance.Score + "";
            if (GameManager.Instance.Score < GameManager.Instance.SpecifiedScore)
            {
                NextLevel.gameObject.SetActive(false);
                StatrOver.gameObject.SetActive(true);
            }
            else
            {
                StatrOver.gameObject.SetActive(false);
                NextLevel.gameObject.SetActive(true);
            }
        }
    
    }
    public void OnRestartClicked()
    {
        GameManager.Instance.Score = 0;
        Time.timeScale = 1;
        if(SceneManager.GetActiveScene().name == "DeskDefense-Medium")
        GameManager.Instance.isFire = false;
        UnpauseIfNeeded();
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }

    public void OnNextLevelClicked()
    {
        GameManager.Instance.Score = 0;
        Time.timeScale = 1;
        UnpauseIfNeeded();
        if (useBuildIndexOrder)
        {
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(next);
            }
            else
            {
                SceneManager.LoadScene(0);
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(nextSceneName))
                SceneManager.LoadScene(nextSceneName);
            GameManager.Instance.isFire = false;
        }
    }
}
