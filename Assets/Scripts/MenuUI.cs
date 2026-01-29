using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuUI : MonoBehaviour
{
    public TMP_InputField NameInput;
    public TMP_Text BestScoreText;
    void Start()
    {
        DataManager.Instance.LoadBestScore();
        BestScoreText.text = $"Best Score : {DataManager.Instance.BestPlayerName} : {DataManager.Instance.BestScore}";
    }

    public void StartGame()
    {
        if(NameInput !=null)
        {
            DataManager.Instance.PlayerName = NameInput.text;
        }
        else
        {
            DataManager.Instance.PlayerName = "Unknown";
        }
        SceneManager.LoadScene("main");
    }
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif

    }
}
