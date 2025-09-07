using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndMenuController : MonoBehaviour
{
    public TMP_InputField username_input;
    public Button username_button;
    private  int max_score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        max_score = PlayerPrefs.GetInt("MaxScoreValue", 1);
        if (GameManager.score < max_score)
        {
            username_input.gameObject.SetActive(false);
            username_button.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update() {
        
    }
    public void SaveScore() {
        PlayerPrefs.SetInt("MaxScoreValue", (int) GameManager.score);
        PlayerPrefs.SetString("MaxScoreName", username_input.text);
        username_input.gameObject.SetActive(false);
        username_button.gameObject.SetActive(false);
    }
    public void reloadGame() {
        GameManager.ResetGame();
        SceneManager.LoadScene("MainGame");
    }
    public void exitGame()
    {
        Application.Quit();
    }
}
