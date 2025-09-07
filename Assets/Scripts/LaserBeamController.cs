using UnityEngine;

public class LaserBeamController : MonoBehaviour
{
    public AudioSource enemyKilledSource;

    public AudioClip enemyKilledClip;


    public Rigidbody2D body;
    public SpriteMask mask;
    private float timer;
    public int[] generationController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mask.transform.localScale = body.transform.localScale * GameManager.LaserBeamRevealSize;
        timer = GameManager.LaserBeamDuration;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0) {
            Destroy(mask.gameObject);
            Destroy(gameObject);
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Enemy")) {
            Destroy(collision.gameObject);
            GameManager.objectGenerator.SpawnEnemy();
            GameManager.score += 150;
            enemyKilledSource.PlayOneShot(enemyKilledClip);
        } else if (collision.gameObject.CompareTag("Player")) { 
            generationController[0] = 0;
            Destroy(mask.gameObject);
            Destroy(gameObject);
        }
        else {
            generationController[0] = 0;
            Destroy(mask.gameObject);
            Destroy(gameObject);
        }
    }

}
