using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public AudioSource backgroundSource;
    public AudioClip backgroundClip;

    public AudioClip gameOverClip;

    public Slider healthBar;
    public Slider skillBar;
    public Slider scoreBar;
    public TextMeshProUGUI healthValueText;
    public TextMeshProUGUI scoreValueText;
    public TextMeshProUGUI maxScoreText;

    private void Awake() {
        GameManager.HUD = this;
        GameManager.maxScore = PlayerPrefs.GetInt("MaxScoreValue", 324);
    }
    private void Start() {
        healthBar.maxValue = GameManager.maxPlayerHealth;
        skillBar.maxValue = GameManager.skillBarMaxValue;
        scoreBar.maxValue = GameManager.maxScore;
        updateHealth();
        maxScoreText.text = $"With {GameManager.maxScore} Points {PlayerPrefs.GetString("MaxScoreName", "Fixie")} has the Best Score. Beat Him !!! ";

        backgroundSource.clip = backgroundClip;
        backgroundSource.loop = true;
        backgroundSource.Play();
    }

    void Update() {
        // Score Update
        GameManager.score += Time.deltaTime * GameManager.random.Next(1, 5);

        updateScore();
    }

    public void updateHealth() {
        healthBar.value = GameManager.currentSharedPlayerHealth;
        healthValueText.text = GameManager.currentSharedPlayerHealth.ToString();

        // Game End Check
        if (GameManager.currentSharedPlayerHealth <= 0) {
            updateScore();
            backgroundSource.Stop();
            backgroundSource.PlayOneShot(gameOverClip);
            SceneManager.LoadScene("EndMenu");
        }
    }
    public void updateSkill() {
        skillBar.value = GameManager.skillBarValue;
    }
    public void updateScore() {
        scoreBar.value = GameManager.score;
        scoreValueText.text = ((int) GameManager.score).ToString();
    }
}
