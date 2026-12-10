using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Sprite floorSprite;
    public Sprite wallSprite;
    public Sprite crateSprite;
    public Sprite socketSprite;
    public Sprite puddleSprite;
    public Sprite sparkSprite;
    public Sprite hatchClosedSprite;
    public Sprite hatchOpenSprite;
    public Sprite playerFront;
    public Sprite playerBack;
    public Sprite playerSide;

    string[][] levels = new string[][]
    {
        new string[]
        {
            "##########",
            "#P.......#",
            "#..C...S.#",
            "#......###",
            "#......~H#",
            "##########"
        },
        new string[]
        {
            "##########",
            "#P.......#",
            "#..C.....#",
            "#.....S..#",
            "#~~~~~~~~#",
            "#...H....#",
            "##########"
        },
        new string[]
        {
            "###########",
            "#P...#....#",
            "#.C..#.C..#",
            "#....#....#",
            "#.S.....S.#",
            "#####~#####",
            "#####H#####"
        },
        new string[]
        {
            "############",
            "#P...#.....#",
            "#.C..#.##S.#",
            "#..#.#.....#",
            "#..........#",
            "#.#..#.....#",
            "######~~~###",
            "######~H~###",
            "############"
        },
        new string[]
        {
            "############",
            "#P..#......#",
            "#.C.#.#C#..#",
            "#...#......#",
            "#.#...##.S.#",
            "#.C.#......#",
            "#S..#.#~~~~#",
            "#####.#~##H#",
            "#####...~###",
            "############"
        }
    };

    int level = 0;
    string state = "play";

    char[,] map;
    GameObject[,] crates;
    int width;
    int height;
    int playerX;
    int playerY;
    bool powerOff = false;

    GameObject board;
    GameObject player;
    GameObject hatch;
    List<GameObject> sparks = new List<GameObject>();

    void Start()
    {
        LoadLevel();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (state == "won")
        {
            return;
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            LoadLevel();
            return;
        }

        if (state == "play")
        {
            if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                Move(0, -1);
            }
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                Move(0, 1);
            }
            else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                Move(-1, 0);
            }
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                Move(1, 0);
            }
        }

        bool blink = (int)(Time.time * 6) % 2 == 0;
        for (int i = 0; i < sparks.Count; i++)
        {
            sparks[i].SetActive(!powerOff && blink);
        }
    }

    void LoadLevel()
    {
        if (board != null)
        {
            Destroy(board);
        }

        board = new GameObject("Board");
        sparks.Clear();

        string[] rows = levels[level];
        height = rows.Length;
        width = rows[0].Length;
        map = new char[width, height];
        crates = new GameObject[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char c = rows[y][x];
                map[x, y] = c;

                MakeSprite(floorSprite, x, y, 0, false);

                if (c == '#')
                {
                    MakeSprite(wallSprite, x, y, 10 + y, true);
                }
                if (c == 'S')
                {
                    GameObject socket = MakeSprite(socketSprite, x, y, 1, false);
                    socket.transform.localScale = new Vector3(4, 4, 1);
                }
                if (c == '~')
                {
                    MakeSprite(puddleSprite, x, y, 1, false);
                    GameObject spark = MakeSprite(sparkSprite, x, y, 2, false);
                    spark.transform.localScale = new Vector3(4, 4, 1);
                    sparks.Add(spark);
                }
                if (c == 'H')
                {
                    hatch = MakeSprite(hatchClosedSprite, x, y, 10 + y, true);
                }
                if (c == 'C')
                {
                    crates[x, y] = MakeSprite(crateSprite, x, y, 10 + y, true);
                    map[x, y] = '.';
                }
                if (c == 'P')
                {
                    playerX = x;
                    playerY = y;
                    map[x, y] = '.';
                }
            }
        }

        player = MakeSprite(playerFront, playerX, playerY, 10 + playerY, true);

        Camera cam = Camera.main;
        cam.transform.position = new Vector3((width - 1) / 2f, -(height - 1) / 2f, -10);
        float sizeForHeight = height / 2f + 1.5f;
        float sizeForWidth = (width / 2f + 1) / cam.aspect;
        cam.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);

        CheckPower();
        state = "play";
    }

    GameObject MakeSprite(Sprite sprite, int x, int y, int order, bool tall)
    {
        GameObject obj = new GameObject(sprite.name);
        obj.transform.parent = board.transform;
        obj.transform.position = GetPosition(x, y, tall);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return obj;
    }

    Vector3 GetPosition(int x, int y, bool tall)
    {
        if (tall)
        {
            return new Vector3(x, -y - 0.5f, 0);
        }
        return new Vector3(x, -y, 0);
    }

    void Move(int dx, int dy)
    {
        SpriteRenderer playerRenderer = player.GetComponent<SpriteRenderer>();
        if (dy == -1)
        {
            playerRenderer.sprite = playerBack;
            playerRenderer.flipX = false;
        }
        if (dy == 1)
        {
            playerRenderer.sprite = playerFront;
            playerRenderer.flipX = false;
        }
        if (dx != 0)
        {
            playerRenderer.sprite = playerSide;
            playerRenderer.flipX = dx > 0;
        }

        int nextX = playerX + dx;
        int nextY = playerY + dy;
        char next = map[nextX, nextY];

        if (next == '#')
        {
            return;
        }
        if (next == 'H' && !powerOff)
        {
            return;
        }

        if (crates[nextX, nextY] != null)
        {
            int crateX = nextX + dx;
            int crateY = nextY + dy;
            char behind = map[crateX, crateY];

            if (behind == '#' || behind == 'H' || behind == '~' || crates[crateX, crateY] != null)
            {
                return;
            }

            GameObject crate = crates[nextX, nextY];
            crates[nextX, nextY] = null;
            crates[crateX, crateY] = crate;
            crate.transform.position = GetPosition(crateX, crateY, true);
            crate.GetComponent<SpriteRenderer>().sortingOrder = 10 + crateY;
        }

        playerX = nextX;
        playerY = nextY;
        player.transform.position = GetPosition(playerX, playerY, true);
        playerRenderer.sortingOrder = 10 + playerY;

        CheckPower();

        if (map[playerX, playerY] == '~' && !powerOff)
        {
            state = "dead";
        }

        if (map[playerX, playerY] == 'H' && powerOff)
        {
            level++;
            if (level >= levels.Length)
            {
                Destroy(board);
                state = "won";
            }
            else
            {
                LoadLevel();
            }
        }
    }

    void CheckPower()
    {
        powerOff = true;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (map[x, y] == 'S' && crates[x, y] == null)
                {
                    powerOff = false;
                }
            }
        }

        if (powerOff)
        {
            hatch.GetComponent<SpriteRenderer>().sprite = hatchOpenSprite;
        }
        else
        {
            hatch.GetComponent<SpriteRenderer>().sprite = hatchClosedSprite;
        }
    }
}
