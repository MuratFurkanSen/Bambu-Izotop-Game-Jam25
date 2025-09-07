using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip superVisionClip;
    public AudioClip healthRegenerationClip;
    public AudioClip laserBeamClip;



    public Rigidbody2D body;
    
    public InputActionReference moveAction;
    public InputActionReference superVisionAction;
    public InputActionReference healthRecahrgeAction;
    public InputActionReference laserBeamAction;
    public Vector2 facingDirection;
    private GameObject fog;


    [HideInInspector]
    public SpriteMask mask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        fog = GameObject.FindGameObjectWithTag("Fog");

        mask.transform.localScale = body.transform.localScale * GameManager.defaultVision;

        moveAction.action.Enable();
        moveAction.action.performed += OnMove;
        superVisionAction.action.Enable();
        superVisionAction.action.performed += OnSuperVision;

        healthRecahrgeAction.action.Enable();
        healthRecahrgeAction.action.performed += OnHealthRecharge;

        laserBeamAction.action.Enable();
        laserBeamAction.action.performed += OnLaserBeam;    
    }

    // Update is called once per frame
    void Update() {
        // Player Speed
        body.linearVelocity = moveAction.action.ReadValue<Vector2>() * GameManager.playerSpeed;

        // Player Vision
        if (mask != null)
        {
            mask.transform.position = body.transform.position;
        }

        // Boost
        float players_distance = Vector2.Distance(GameManager.players.First().position, GameManager.players.Last().position);

        if (players_distance <= GameManager.boostDistance)
        {
            mask.transform.localScale = body.transform.localScale * GameManager.boostedVision;

            GameManager.skillBarValue += Time.deltaTime * GameManager.skillGainMuliplier;
            GameManager.HUD.updateSkill();
        }
        else
        {
            mask.transform.localScale = body.transform.localScale * GameManager.defaultVision;
        }
    }

    public void OnMove(InputAction.CallbackContext context) {
        Vector2 vec = moveAction.action.ReadValue<Vector2>();
        if (vec != Vector2.zero)
        {
            facingDirection = vec;
        }
    }

    void OnSuperVision(InputAction.CallbackContext context)
    {
        if (GameManager.skillBarValue < GameManager.skillBarMaxValue)
        {
            return;
        }
        GameManager.skillBarValue = 0;
        GameManager.HUD.updateSkill();
        fog.gameObject.SetActive(false);
        audioSource.PlayOneShot(superVisionClip);
        Invoke("EndSuperVision", GameManager.superVisionDuration);
    }
    void EndSuperVision() {
        fog.gameObject.SetActive(true);
    }
    void OnHealthRecharge(InputAction.CallbackContext context)
    {
        if (GameManager.skillBarValue < GameManager.skillBarMaxValue)
        {
            return;
        }
        GameManager.skillBarValue = 0;
        GameManager.HUD.updateSkill();
        GameManager.currentSharedPlayerHealth = Math.Min(GameManager.currentSharedPlayerHealth + GameManager.healthRegenerationAmount, GameManager.maxPlayerHealth);
        GameManager.HUD.updateHealth();
        audioSource.PlayOneShot(healthRegenerationClip);
    }
    void OnLaserBeam(InputAction.CallbackContext context) {
        if (GameManager.skillBarValue < GameManager.skillBarMaxValue)
        {
            return;
        }
        GameManager.skillBarValue = 0;
        GameManager.HUD.updateSkill();
        foreach (Transform transform in GameManager.players) {
            Vector2 currFacingDirection = transform.gameObject.GetComponent<PlayerMovement>().facingDirection;
            Rigidbody2D currBody = transform.gameObject.GetComponent<PlayerMovement>().body;
            float pos_x = (currBody.transform.position.x + currFacingDirection.x) / GameManager.cellSize;
            float pos_y = (currBody.transform.position.y + currFacingDirection.y) / GameManager.cellSize;
            GameManager.objectGenerator.SpawnLaserBeam(new Vector2(pos_x, pos_y), new Vector2(currFacingDirection.x/GameManager.cellSize, currFacingDirection.y / GameManager.cellSize));
        }
        audioSource.PlayOneShot(laserBeamClip);

    }
}
