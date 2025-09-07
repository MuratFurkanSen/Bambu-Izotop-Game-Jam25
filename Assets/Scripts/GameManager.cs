using System.Collections.Generic;
using UnityEngine;

public static class GameManager
{
    // Easy Acces Data Holders
    public static ObjectGenerator objectGenerator;
    public static HUDManager HUD;

    public static List<Transform> players = new List<Transform>();
    public static List<Transform> enemies = new List<Transform>();
    public static System.Random random = new System.Random();
    public static bool[,] maze;

    // General Game Config
    public static int cellSize = 1;
    public static int mazeSize = 17;
    public static int playerSpeed = 7;
    public static int enemySpeed = 2;
    public static int mazePositionX = 0;
    public static int mazePositionY = 0;

    // Player Status
    public static int maxScore;
    public static float score = 0;
    public static int maxPlayerHealth = 100;
    public static int currentSharedPlayerHealth = 100;


    // Enemy Configs
    public static int startEnemyCount = 2;
    public static int spawnEnemyDistance = 8;

    public static Color originalColor = Color.black;
    public static Color glowColor = new Color(104/255f, 42/255f, 147/255f, 1f);
    public static float glowDuration = 1.3f;


    // Skill Configs
    public static float skillBarValue = 0;
    public static float skillBarMaxValue = 100;

    public static float skillGainMuliplier = 4.5f;
    public static float boostDistance = 5f;
    

    public static float defaultVision = 25f;
    public static float boostedVision = 36f;
    public static float superVisionDuration = 7f;
    

    public static int healthRegenerationAmount = 30;

    public static float LaserBeamDuration = 0.3f;
    public static float LaserBeamSpreadSpeed = 0.13f;
    public static float LaserBeamRevealSize = 14f;  

    public static void ResetGame() {
        objectGenerator = null;
        HUD = null;

        players = new List<Transform>();
        enemies = new List<Transform>();
        random = new System.Random();
        maze = null;

        // General Game Config
        cellSize = 1;
        mazeSize = 17;
        playerSpeed = 7;
        enemySpeed = 2;
        mazePositionX = 0;
        mazePositionY = 0;

        // Player Status
        maxScore = 1;
        score = 0;
        maxPlayerHealth = 100;
        currentSharedPlayerHealth = 100;


        // Enemy Configs
        startEnemyCount = 2;
        spawnEnemyDistance = 8;

        originalColor = Color.black;
        glowColor = new Color(104/255f, 42/255f, 147/255f, 1f);
        glowDuration = 1.3f;


        // Skill Configs
        skillBarValue = 0;
        skillBarMaxValue = 100;

        skillGainMuliplier = 4.5f;
        boostDistance = 5f;
    

        defaultVision = 25f;
        boostedVision = 36f;
        superVisionDuration = 7f;
    

        healthRegenerationAmount = 30;

        LaserBeamDuration = 0.3f;
        LaserBeamSpreadSpeed = 0.13f;
        LaserBeamRevealSize = 14f;  


    }

}
