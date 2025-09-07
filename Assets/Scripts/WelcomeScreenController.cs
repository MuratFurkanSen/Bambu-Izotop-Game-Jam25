using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class WelcomeScreenController : MonoBehaviour
{
    public Image image;
    public InputActionReference StartAction;
    public TextMeshProUGUI highScoreText;
    private Color aqua;
    private Color pink;
    private float lastUpdatedTime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aqua = new Color(0, 236 / 255f, 1f, 1f);
        pink = new Color(1f, 98 / 255f, 212 / 255f, 1f);
        image.color = aqua;
        lastUpdatedTime = 0;

        StartAction.action.Enable();
        StartAction.action.performed += OnClick;
    }

    // Update is called once per frame
    void Update()
    {
        lastUpdatedTime += Time.deltaTime;
        if (lastUpdatedTime > 0.7f)
        {
            lastUpdatedTime = 0;
            if (image.color == aqua)
            {
                image.color = pink;
            }
            else
            {
                image.color = aqua;
            }
        }
    }
    public void OnClick()
    {
        SceneManager.LoadScene("MainGame");
    }
    public void OnClick(InputAction.CallbackContext context)
    {
        OnClick();
    }
}
