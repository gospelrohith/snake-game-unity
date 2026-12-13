using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Snake : MonoBehaviour
{
    // =========================================================
    // SNAKE MAZE GAME - MASTER CONTROLLER
    // =========================================================

    [Header("MOVEMENT")]
    public float moveSpeed = 5f;
    public float boostSpeed = 9f;

    [Header("SNAKE BODY")]
    public int startingBody = 3;
    public float bodySpacing = 0.65f;

    [Header("LEVEL")]
    public int foodPerLevel = 5;

    [Header("ARENA")]
    public float arenaWidth = 10f;
    public float arenaHeight = 5f;

    [Header("FOOD")]
    public float foodEatDistance = 0.8f;

    // =========================================================
    // GAME DATA
    // =========================================================

    private int score = 0;
    private int level = 1;

    private float currentSpeed;

    private bool isPaused = false;
    private bool gameOver = false;

    // =========================================================
    // MOVEMENT DATA
    // =========================================================

    private Vector3 startPosition;

    private Vector3 moveDirection = Vector3.right;

    // =========================================================
    // OBJECT REFERENCES
    // =========================================================

    private GameObject food;

    private SpriteRenderer headRenderer;

    private Sprite squareSprite;

    // =========================================================
    // SNAKE BODY
    // =========================================================

    private readonly List<Transform> bodyParts =
        new List<Transform>();

    private readonly List<Vector3> positionHistory =
        new List<Vector3>();

    // =========================================================
    // MAZE WALLS
    // =========================================================

    private readonly List<GameObject> mazeWalls =
        new List<GameObject>();

    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        startPosition = transform.position;

        currentSpeed = moveSpeed;

        headRenderer =
            GetComponent<SpriteRenderer>();

        // Create internal square sprite
        squareSprite =
            CreateSquareSprite();

        // Create position history
        for (int i = 0; i < 1000; i++)
        {
            positionHistory.Add(
                transform.position
            );
        }

        // Create starting body
        for (int i = 0; i < startingBody; i++)
        {
            AddBodyPart();
        }

        // Create maze
        CreateMaze();

        // Create food
        CreateFood();

        UpdateHeadVisual();
    }

    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        HandleInput();

        if (isPaused)
            return;

        if (gameOver)
            return;

        MoveSnake();

        MoveBody();

        CheckFood();

        CheckWallCollision();

        CheckArenaBoundary();
    }

    // =========================================================
    // INPUT
    // =========================================================

    private void HandleInput()
    {
        if (Keyboard.current == null)
            return;

        // -----------------------------------------------------
        // PAUSE
        // -----------------------------------------------------

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            isPaused = !isPaused;
        }

        // -----------------------------------------------------
        // RESET
        // -----------------------------------------------------

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetGame();
            return;
        }

        if (gameOver)
            return;

        // -----------------------------------------------------
        // UP
        // -----------------------------------------------------

        if (
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed
        )
        {
            moveDirection = Vector3.up;
        }

        // -----------------------------------------------------
        // DOWN
        // -----------------------------------------------------

        if (
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed
        )
        {
            moveDirection = Vector3.down;
        }

        // -----------------------------------------------------
        // LEFT
        // -----------------------------------------------------

        if (
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed
        )
        {
            moveDirection = Vector3.left;
        }

        // -----------------------------------------------------
        // RIGHT
        // -----------------------------------------------------

        if (
            Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed
        )
        {
            moveDirection = Vector3.right;
        }

        // -----------------------------------------------------
        // BOOST
        // -----------------------------------------------------

        if (Keyboard.current.spaceKey.isPressed)
        {
            currentSpeed = boostSpeed;
        }
        else
        {
            currentSpeed = moveSpeed;
        }
    }

    // =========================================================
    // MOVE SNAKE HEAD
    // =========================================================

    private void MoveSnake()
    {
        Vector3 oldPosition =
            transform.position;

        transform.position +=
            moveDirection *
            currentSpeed *
            Time.deltaTime;

        // Store previous position
        positionHistory.Insert(
            0,
            oldPosition
        );

        // Limit history
        int maxHistory =
            Mathf.Max(
                1000,
                bodyParts.Count * 100
            );

        if (positionHistory.Count > maxHistory)
        {
            positionHistory.RemoveAt(
                positionHistory.Count - 1
            );
        }

        // Rotate head
        if (moveDirection != Vector3.zero)
        {
            float angle =
                Mathf.Atan2(
                    moveDirection.y,
                    moveDirection.x
                ) * Mathf.Rad2Deg;

            transform.rotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    angle
                );
        }
    }

    // =========================================================
    // MOVE BODY
    // =========================================================

    private void MoveBody()
    {
        for (
            int i = 0;
            i < bodyParts.Count;
            i++
        )
        {
            if (positionHistory.Count == 0)
                return;

            int historyIndex =
                Mathf.RoundToInt(
                    (i + 1) *
                    bodySpacing *
                    20f
                );

            historyIndex =
                Mathf.Clamp(
                    historyIndex,
                    0,
                    positionHistory.Count - 1
                );

            bodyParts[i].position =
                positionHistory[
                    historyIndex
                ];
        }
    }

    // =========================================================
    // ADD BODY
    // =========================================================

    private void AddBodyPart()
    {
        GameObject body =
            new GameObject(
                "SnakeBody_" +
                bodyParts.Count
            );

        SpriteRenderer renderer =
            body.AddComponent<SpriteRenderer>();

        renderer.sprite =
            squareSprite;

        renderer.color =
            new Color(
                0.2f,
                1f,
                0.2f
            );

        renderer.sortingOrder = 3;

        Vector3 spawnPosition =
            transform.position;

        if (bodyParts.Count > 0)
        {
            spawnPosition =
                bodyParts[
                    bodyParts.Count - 1
                ].position;
        }

        body.transform.position =
            spawnPosition;

        body.transform.localScale =
            Vector3.one * 0.85f;

        bodyParts.Add(
            body.transform
        );
    }

    // =========================================================
    // CREATE FOOD
    // =========================================================

    private void CreateFood()
    {
        food =
            new GameObject("Food");

        SpriteRenderer renderer =
            food.AddComponent<SpriteRenderer>();

        renderer.sprite =
            squareSprite;

        renderer.color =
            Color.red;

        renderer.sortingOrder = 4;

        food.transform.localScale =
            Vector3.one * 0.65f;

        SpawnFood();
    }

    // =========================================================
    // SPAWN FOOD
    // =========================================================

    private void SpawnFood()
    {
        if (food == null)
            return;

        for (
            int attempt = 0;
            attempt < 100;
            attempt++
        )
        {
            float x =
                Random.Range(
                    -arenaWidth + 1f,
                    arenaWidth - 1f
                );

            float y =
                Random.Range(
                    -arenaHeight + 1f,
                    arenaHeight - 1f
                );

            Vector3 foodPosition =
                new Vector3(
                    x,
                    y,
                    0f
                );

            Collider2D wall =
                Physics2D.OverlapCircle(
                    foodPosition,
                    0.5f
                );

            if (wall == null)
            {
                food.transform.position =
                    foodPosition;

                return;
            }
        }
    }

    // =========================================================
    // FOOD DETECTION
    // =========================================================

    private void CheckFood()
    {
        if (food == null)
            return;

        float distance =
            Vector3.Distance(
                transform.position,
                food.transform.position
            );

        if (
            distance <=
            foodEatDistance
        )
        {
            EatFood();
        }
    }

    // =========================================================
    // EAT FOOD
    // =========================================================

    private void EatFood()
    {
        score++;

        // Grow
        AddBodyPart();

        // Increase difficulty
        moveSpeed += 0.1f;

        boostSpeed += 0.15f;

        // Level up
        if (
            score %
            foodPerLevel ==
            0
        )
        {
            NextLevel();
        }
        else
        {
            SpawnFood();
        }
    }

    // =========================================================
    // NEXT LEVEL
    // =========================================================

    private void NextLevel()
    {
        level++;

        // Keep maximum level at 3 for now
        if (level > 3)
        {
            level = 3;
        }

        // Rebuild maze
        CreateMaze();

        // Reset position
        transform.position =
            startPosition;

        transform.rotation =
            Quaternion.identity;

        moveDirection =
            Vector3.right;

        // Reset history
        positionHistory.Clear();

        for (int i = 0; i < 1000; i++)
        {
            positionHistory.Add(
                transform.position
            );
        }

        SpawnFood();
    }

    // =========================================================
    // CREATE MAZE
    // =========================================================

    private void CreateMaze()
    {
        ClearMaze();

        // -----------------------------------------------------
        // OUTER WALL - TOP
        // -----------------------------------------------------

        CreateWall(
            new Vector3(
                0f,
                arenaHeight,
                0f
            ),
            new Vector3(
                arenaWidth * 2f,
                0.4f,
                1f
            )
        );

        // -----------------------------------------------------
        // OUTER WALL - BOTTOM
        // -----------------------------------------------------

        CreateWall(
            new Vector3(
                0f,
                -arenaHeight,
                0f
            ),
            new Vector3(
                arenaWidth * 2f,
                0.4f,
                1f
            )
        );

        // -----------------------------------------------------
        // OUTER WALL - LEFT
        // -----------------------------------------------------

        CreateWall(
            new Vector3(
                -arenaWidth,
                0f,
                0f
            ),
            new Vector3(
                0.4f,
                arenaHeight * 2f,
                1f
            )
        );

        // -----------------------------------------------------
        // OUTER WALL - RIGHT
        // -----------------------------------------------------

        CreateWall(
            new Vector3(
                arenaWidth,
                0f,
                0f
            ),
            new Vector3(
                0.4f,
                arenaHeight * 2f,
                1f
            )
        );

        // =====================================================
        // LEVEL 1
        // =====================================================

        if (level == 1)
        {
            CreateWall(
                new Vector3(
                    -5f,
                    2f,
                    0f
                ),
                new Vector3(
                    4f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    1.5f,
                    0f
                ),
                new Vector3(
                    4f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -5f,
                    -2f,
                    0f
                ),
                new Vector3(
                    4f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    -1.5f,
                    0f
                ),
                new Vector3(
                    4f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -2f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    4f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    2f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    4f,
                    1f
                )
            );
        }

        // =====================================================
        // LEVEL 2
        // =====================================================

        else if (level == 2)
        {
            CreateWall(
                new Vector3(
                    -5f,
                    2.5f,
                    0f
                ),
                new Vector3(
                    5f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    2f,
                    0f
                ),
                new Vector3(
                    5f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -5f,
                    -2.5f,
                    0f
                ),
                new Vector3(
                    5f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    -2f,
                    0f
                ),
                new Vector3(
                    5f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -3f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    3f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    0f,
                    2f,
                    0f
                ),
                new Vector3(
                    3f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    0f,
                    -2f,
                    0f
                ),
                new Vector3(
                    3f,
                    0.5f,
                    1f
                )
            );
        }

        // =====================================================
        // LEVEL 3
        // =====================================================

        else
        {
            CreateWall(
                new Vector3(
                    -5f,
                    3f,
                    0f
                ),
                new Vector3(
                    6f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    2.5f,
                    0f
                ),
                new Vector3(
                    6f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -5f,
                    -3f,
                    0f
                ),
                new Vector3(
                    6f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    5f,
                    -2.5f,
                    0f
                ),
                new Vector3(
                    6f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    -3f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    6f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    3f,
                    0f,
                    0f
                ),
                new Vector3(
                    0.5f,
                    6f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    0f,
                    1.5f,
                    0f
                ),
                new Vector3(
                    3f,
                    0.5f,
                    1f
                )
            );

            CreateWall(
                new Vector3(
                    0f,
                    -1.5f,
                    0f
                ),
                new Vector3(
                    3f,
                    0.5f,
                    1f
                )
            );
        }
    }

    // =========================================================
    // CREATE WALL
    // =========================================================

    private void CreateWall(
        Vector3 position,
        Vector3 scale
    )
    {
        GameObject wall =
            new GameObject(
                "MazeWall"
            );

        SpriteRenderer renderer =
            wall.AddComponent<SpriteRenderer>();

        renderer.sprite =
            squareSprite;

        renderer.color =
            new Color(
                0.12f,
                0.15f,
                0.20f
            );

        renderer.sortingOrder = 2;

        wall.transform.position =
            position;

        wall.transform.localScale =
            scale;

        BoxCollider2D collider =
            wall.AddComponent<BoxCollider2D>();

        collider.size =
            Vector2.one;

        mazeWalls.Add(
            wall
        );
    }

    // =========================================================
    // WALL COLLISION
    // =========================================================

    private void CheckWallCollision()
    {
        Vector2 position =
            transform.position;

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                position,
                0.35f
            );

        foreach (
            Collider2D hit
            in hits
        )
        {
            if (
                hit.gameObject.name
                    .Contains(
                        "MazeWall"
                    )
            )
            {
                GameOver();

                return;
            }
        }
    }

    // =========================================================
    // ARENA BOUNDARY
    // =========================================================

    private void CheckArenaBoundary()
    {
        if (
            transform.position.x >
            arenaWidth + 0.3f ||

            transform.position.x <
            -arenaWidth - 0.3f ||

            transform.position.y >
            arenaHeight + 0.3f ||

            transform.position.y <
            -arenaHeight - 0.3f
        )
        {
            GameOver();
        }
    }

    // =========================================================
    // GAME OVER
    // =========================================================

    private void GameOver()
    {
        gameOver = true;
        isPaused = false;
    }

    // =========================================================
    // RESET
    // =========================================================

    private void ResetGame()
    {
        score = 0;

        level = 1;

        moveSpeed = 5f;

        boostSpeed = 9f;

        currentSpeed =
            moveSpeed;

        isPaused = false;

        gameOver = false;

        transform.position =
            startPosition;

        transform.rotation =
            Quaternion.identity;

        moveDirection =
            Vector3.right;

        // Delete body
        for (
            int i = bodyParts.Count - 1;
            i >= 0;
            i--
        )
        {
            if (
                bodyParts[i] != null
            )
            {
                Destroy(
                    bodyParts[i]
                        .gameObject
                );
            }
        }

        bodyParts.Clear();

        // Rebuild body
        for (
            int i = 0;
            i < startingBody;
            i++
        )
        {
            AddBodyPart();
        }

        // Reset history
        positionHistory.Clear();

        for (
            int i = 0;
            i < 1000;
            i++
        )
        {
            positionHistory.Add(
                transform.position
            );
        }

        CreateMaze();

        SpawnFood();
    }

    // =========================================================
    // SQUARE SPRITE
    // =========================================================

    private Sprite CreateSquareSprite()
    {
        Texture2D texture =
            new Texture2D(
                32,
                32
            );

        Color[] pixels =
            new Color[
                32 * 32
            ];

        for (
            int i = 0;
            i < pixels.Length;
            i++
        )
        {
            pixels[i] =
                Color.white;
        }

        texture.SetPixels(
            pixels
        );

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(
                0,
                0,
                32,
                32
            ),
            new Vector2(
                0.5f,
                0.5f
            ),
            32
        );
    }

    // =========================================================
    // CLEAR MAZE
    // =========================================================

    private void ClearMaze()
    {
        for (
            int i = mazeWalls.Count - 1;
            i >= 0;
            i--
        )
        {
            if (
                mazeWalls[i] != null
            )
            {
                Destroy(
                    mazeWalls[i]
                );
            }
        }

        mazeWalls.Clear();
    }

    // =========================================================
    // HEAD VISUAL
    // =========================================================

    private void UpdateHeadVisual()
    {
        if (
            headRenderer != null
        )
        {
            headRenderer.color =
                new Color(
                    1f,
                    0.85f,
                    0.1f
                );
        }
    }

    // =========================================================
    // UI
    // =========================================================

    private void OnGUI()
    {
        GUIStyle style =
            new GUIStyle();

        style.fontSize = 22;

        style.fontStyle =
            FontStyle.Bold;

        style.normal.textColor =
            Color.white;

        // TITLE
        GUI.Label(
            new Rect(
                20,
                20,
                300,
                35
            ),
            "SNAKE GAME",
            style
        );

        // SCORE
        GUI.Label(
            new Rect(
                20,
                55,
                300,
                30
            ),
            "Score: " +
            score,
            style
        );

        // LEVEL
        GUI.Label(
            new Rect(
                20,
                90,
                300,
                30
            ),
            "Level: " +
            level,
            style
        );

        // SPEED
        GUI.Label(
            new Rect(
                20,
                125,
                300,
                30
            ),
            "Speed: " +
            currentSpeed.ToString(
                "0.0"
            ),
            style
        );

        // PAUSED
        if (isPaused)
        {
            GUIStyle pauseStyle =
                new GUIStyle();

            pauseStyle.fontSize = 50;

            pauseStyle.fontStyle =
                FontStyle.Bold;

            pauseStyle.alignment =
                TextAnchor.MiddleCenter;

            pauseStyle.normal.textColor =
                Color.yellow;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 150,
                    Screen.height / 2 - 60,
                    300,
                    100
                ),
                "PAUSED",
                pauseStyle
            );
        }

        // GAME OVER
        if (gameOver)
        {
            GUIStyle gameOverStyle =
                new GUIStyle();

            gameOverStyle.fontSize = 48;

            gameOverStyle.fontStyle =
                FontStyle.Bold;

            gameOverStyle.alignment =
                TextAnchor.MiddleCenter;

            gameOverStyle.normal.textColor =
                Color.red;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 250,
                    Screen.height / 2 - 100,
                    500,
                    100
                ),
                "YOU ARE OUT!",
                gameOverStyle
            );

            GUIStyle restartStyle =
                new GUIStyle();

            restartStyle.fontSize = 24;

            restartStyle.fontStyle =
                FontStyle.Bold;

            restartStyle.alignment =
                TextAnchor.MiddleCenter;

            restartStyle.normal.textColor =
                Color.white;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 200,
                    Screen.height / 2,
                    400,
                    50
                ),
                "Press R to Restart",
                restartStyle
            );
        }
    }

    // =========================================================
    // CLEANUP
    // =========================================================

    private void OnDestroy()
    {
        for (
            int i = bodyParts.Count - 1;
            i >= 0;
            i--
        )
        {
            if (
                bodyParts[i] != null
            )
            {
                Destroy(
                    bodyParts[i]
                        .gameObject
                );
            }
        }

        ClearMaze();
    }
}