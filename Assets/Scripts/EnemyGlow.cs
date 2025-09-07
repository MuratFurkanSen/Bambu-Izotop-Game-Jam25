using UnityEngine;

public class EnemyGlow : MonoBehaviour
{

    public SpriteRenderer sprite;
    private float timer;

    void Start()
    {
        sprite.color = GameManager.glowColor;
        sprite.sortingLayerName = "Fog";
        sprite.sortingOrder = 1;
        timer = GameManager.glowDuration;
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            float t = 1 - (timer / GameManager.glowDuration); 
            sprite.color = Color.Lerp(GameManager.glowColor, GameManager.originalColor, t);
        }
        else
        {
            sprite.color = GameManager.originalColor;
            sprite.sortingLayerName = "Default";
            sprite.sortingOrder = 0;
            Destroy(this); 
        }
    }
}
