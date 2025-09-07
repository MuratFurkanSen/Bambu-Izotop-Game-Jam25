using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;


public class EnemyPathfinder : MonoBehaviour
{
    public AudioSource damageTakenSource;
    public AudioClip damageTakenClip;
    public SpriteRenderer sprite;
    public Rigidbody2D body;
    private List<Transform> targetPositions = new List<Transform>();
    private GameObject[] players;
    

    void Start() {
        body = GetComponent<Rigidbody2D>();
        players = GameObject.FindGameObjectsWithTag("Player");
        StartCoroutine(GlowFade());
    }

    void Update() {
        targetPositions.Clear();
        foreach (GameObject p in players) {
            targetPositions.Add(p.transform);
        }
        Transform closest = findClosestPlayer(targetPositions);
        Vector2 closest_vec = new Vector2(closest.position.x, closest.position.y);
        List<Vector2> path = findShortestPath(closest_vec);
        if (path.Count == 0) {
            return;
        }
        Vector2 nextCellPos = path.First() * GameManager.cellSize;
        Vector2 direction = (nextCellPos - body.position).normalized;

        body.linearVelocity = direction * GameManager.enemySpeed;

        if (Vector2.Distance(body.position, nextCellPos) < 0.15f)
        {
            body.position = nextCellPos;
        }
    }

    Transform findClosestPlayer(List<Transform> players) {
        float min_dist = float.MaxValue;
        Transform ClosestPlayerLoc = null;
        
        foreach (Transform t in players) {
            float curr_dist = Vector2.Distance(t.position, body.position);
            if (curr_dist < min_dist) {
                min_dist = curr_dist;
                ClosestPlayerLoc = t;
            }
        }
        return ClosestPlayerLoc;
    }
    List<Vector2> findShortestPath(Vector2 target) {
        Vector2Int[] dirs = new Vector2Int[] { new Vector2Int(0,1), new Vector2Int(0,-1), new Vector2Int(-1,0), new Vector2Int(1,0)};
        List<Vector2> path = new List<Vector2>();

        Vector2Int startGridLoc = new Vector2Int(Mathf.RoundToInt(body.transform.position.x / GameManager.cellSize), Mathf.RoundToInt(body.transform.position.y / GameManager.cellSize));
        Vector2Int targetGridLoc = new Vector2Int (Mathf.RoundToInt(target.x/GameManager.cellSize), Mathf.RoundToInt(target.y / GameManager.cellSize));

        bool[,] visited = new bool[GameManager.maze.GetLength(0), GameManager.maze.GetLength(1)];
        Dictionary<Vector2Int,Vector2Int> origin_history = new Dictionary<Vector2Int, Vector2Int>();
        visited[startGridLoc.y,startGridLoc.x] = true;

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(startGridLoc);
        while (queue.Count > 0) {
            Vector2Int current = queue.Dequeue();
            if (current == targetGridLoc) {

                Vector2Int latest = current;
                while (latest != startGridLoc) {
                    path.Add(latest);
                    latest = origin_history[latest];
                }
                path.Reverse();
                return path;
            }
            foreach (Vector2Int dir in dirs) {
                Vector2Int next = current + dir;
                if ((next.x > 0) && (next.y >0) &&
                    (next.x < GameManager.maze.GetLength(1))&&(next.y < GameManager.maze.GetLength(0)) &&
                    !visited[next.y, next.x] && !GameManager.maze[next.y, next.x]) {

                    queue.Enqueue(next);
                    origin_history.Add(next, current);
                    visited[next.y, next.x] = true;
                }
            }
        }
        return null;
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            
            GameManager.currentSharedPlayerHealth -= 10;
            GameManager.HUD.updateHealth();
            GameManager.objectGenerator.SpawnEnemy();
            Destroy(gameObject);
            damageTakenSource.PlayOneShot(damageTakenClip);
        }
    }

    IEnumerator GlowFade() {
        float timer = GameManager.glowDuration;
        Color glow = GameManager.glowColor;

        // Make sure sprite is on top while glowing
        sprite.sortingLayerName = "Fog";
        sprite.sortingOrder = 1;

        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            float alpha = timer / GameManager.glowDuration; // alpha goes from 1 -> 0
            sprite.color = new Color(glow.r, glow.g, glow.b, alpha);
            yield return null;
        }

        // Finish
        sprite.color = GameManager.originalColor;
        sprite.sortingLayerName = "Default";
        sprite.sortingOrder = 0;
    }



}
