using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;
using System.Collections;
using System;

public class ObjectGenerator : MonoBehaviour
{
    private int size = GameManager.mazeSize;
    private float cellSize = GameManager.cellSize;

    public GameObject wallPrefab;
    public GameObject playerPrefab1;
    public GameObject playerPrefab2;
    public GameObject maskPrefab;
    public GameObject enemyPrefab;
    public GameObject laserBeam;


    private void Awake()
    {
        GameManager.objectGenerator = this;
    }

    void Start()
    {
        GenerateMaze();
        DrawMaze();
        SpawnPlayers();
        SpawnEnemy();
        SpawnEnemy();
    }

    void GenerateMaze()
    {
        GameManager.maze = new bool[size, size];

        // Fill everything with walls first
        for (int x = 0; x < size; x++) {
            for (int y = 0; y < size; y++) {
                GameManager.maze[y, x] = true;
            }
        }

        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(1, 1);
        GameManager.maze[start.y, start.x] = false;
        stack.Push(start);

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Pop();
            List<Vector2Int> neighbors = new List<Vector2Int>();

            foreach (Vector2Int dir in new Vector2Int[] {
                new Vector2Int(2,0), new Vector2Int(-2,0),
                new Vector2Int(0,2), new Vector2Int(0,-2)
            })
            {
                Vector2Int neighbor = current + dir;
                if (neighbor.x > 0 && neighbor.x < size - 1 && neighbor.y > 0 && neighbor.y < size - 1)
                {
                    if (GameManager.maze[neighbor.y, neighbor.x] == true)
                        neighbors.Add(neighbor);
                }
            }

            if (neighbors.Count > 0)
            {
                stack.Push(current);
                Vector2Int chosen = neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
                Vector2Int wall = current + (chosen - current) / 2;
                GameManager.maze[chosen.y, chosen.x] = false;
                GameManager.maze[wall.y, wall.x] = false;
                stack.Push(chosen);
            }
        }

        // Make the Center Plus Empty
        for (int i = 1; i < size-1; i++) {
            GameManager.maze[i,size/2] = false;
            GameManager.maze[size / 2, i] = false;
        }

    }

    void DrawMaze() {
        for (int x = 0; x < size; x++) {
            for (int y = 0; y < size; y++) {
                if (GameManager.maze[y, x])
                    Instantiate(wallPrefab, new Vector3((x + GameManager.mazePositionX) * cellSize, (y+GameManager.mazePositionY) * cellSize, 0), Quaternion.identity);
            }
        }
    }
    Vector2Int GetRandomSpawn() {
        Vector2Int pos;
        do
        {
            pos = new Vector2Int(UnityEngine.Random.Range(0, size), UnityEngine.Random.Range(0, size));
        } while (GameManager.maze[pos.y, pos.x]); // repeat if wall
        return pos;
    }

    void SpawnPlayers() {
        Vector2Int p1 = GetRandomSpawn();
        Vector2Int p2 = GetRandomSpawn();
        while (p2 == p1) p2 = GetRandomSpawn();

        

        // Spawn Players
        GameObject player1 = Instantiate(playerPrefab1, new Vector3(p1.x * cellSize, p1.y * cellSize, 0), Quaternion.identity);
        GameObject player2 = Instantiate(playerPrefab2, new Vector3(p2.x * cellSize, p2.y * cellSize, 0), Quaternion.identity);

        player1.GetComponent<PlayerMovement>().mask = Instantiate(maskPrefab, new Vector3(p1.x * cellSize, p1.y * cellSize, 0), Quaternion.identity).GetComponent<SpriteMask>();
        player2.GetComponent<PlayerMovement>().mask = Instantiate(maskPrefab, new Vector3(p2.x * cellSize, p2.y * cellSize, 0), Quaternion.identity).GetComponent<SpriteMask>();
        player1.SetActive(true);
        player2.SetActive(true);

        GameManager.players.Add(player1.transform);
        GameManager.players.Add(player2.transform);
    }
    
    public void SpawnEnemy() {
        // Spawn Mob
        Vector2Int e = GetRandomSpawn();

        while ((Vector2.Distance(e, GameManager.players.First().position) < GameManager.spawnEnemyDistance)  
            || (Vector2.Distance(e, GameManager.players.Last().position) < GameManager.spawnEnemyDistance)) {
                e = GetRandomSpawn(); 
            }
            Instantiate(enemyPrefab, new Vector3(e.x * cellSize, e.y * cellSize, 0), Quaternion.identity);
    }
    

    public void SpawnLaserBeam(Vector2 position, Vector2 direction) {
        StartCoroutine(SpawnLaserBeamCoroutine(position,direction));
    }
    private IEnumerator SpawnLaserBeamCoroutine(Vector2 position, Vector2 direction) {
        // Spawn Beam
        int[] generationController = new int[] { 1 };
        Vector2 currPosition = position;

        while (!GameManager.maze[ (int) Math.Round(currPosition.y, 0),(int) Math.Round(currPosition.x, 0)]){
            GameObject beam = Instantiate(laserBeam, new Vector3(currPosition.x*GameManager.cellSize, currPosition.y*GameManager.cellSize, 0), Quaternion.identity);
            beam.GetComponent<LaserBeamController>().mask = Instantiate(maskPrefab, new Vector3(currPosition.x * GameManager.cellSize, currPosition.y * GameManager.cellSize,0 ), Quaternion.identity).GetComponent<SpriteMask>();
            beam.GetComponent<LaserBeamController>().generationController = generationController;
            if (direction.x == 0) {
                beam.transform.localScale = new Vector3(beam.transform.localScale.x, 1, 0);
            } else {
                beam.transform.localScale = new Vector3(1, beam.transform.localScale.y, 0);
            }
                beam.SetActive(true);
            currPosition += direction;
            if (generationController[0] == 0) {
                break;
            }
            yield return new WaitForSeconds(GameManager.LaserBeamSpreadSpeed);
        }
    }
}
