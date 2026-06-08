using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameController_Messy : MonoBehaviour
{
    public static GameController_Messy instance;

    [Header("Prefabs")]
    public GameObject bulletPrefab;
    public GameObject enemyPrefab;
    public GameObject explosionPrefab;
    public Transform playerFirePoint;

    //states
    private IGameState currentState;
    public PlayingState playingState;
    public PausedState pausedState;
    public GameOverState gameOverState;

    //commands
    private ICommand shootCommand;
    private ICommand pauseCommand;
    private ICommand restartCommand;

    //lowk shouldve just did a separate pool script but whatever
    private List<GameObject> bulletPool = new List<GameObject>();
    private List<GameObject> enemyPool = new List<GameObject>();
    private List<GameObject> explosionPool = new List<GameObject>();

    private int enemiesReachedPlayerCount = 0;

    private void Awake()
    {
        instance = this;

        // Warmup Pools
        for (int i = 0; i < 15; i++)
        {
            GameObject b = Instantiate(bulletPrefab);
            b.SetActive(false);
            bulletPool.Add(b);
        }
        for (int i = 0; i < 10; i++)
        {
            GameObject e = Instantiate(enemyPrefab);
            e.SetActive(false);
            enemyPool.Add(e);
        }
        for (int i = 0; i < 5; i++)
        {
            GameObject ex = Instantiate(explosionPrefab);
            ex.SetActive(false);
            explosionPool.Add(ex);
        }
    }

    private void Start()
    {
        playingState = new PlayingState();
        pausedState = new PausedState();
        gameOverState = new GameOverState();

        TransitionToState(playingState);

        shootCommand = new ShootCommand(this);
        pauseCommand = new PauseCommand(this);
        restartCommand = new RestartCommand(this);
    }

    private void Update()
    {
        if (currentState != null)
        {
            currentState.Tick(this);
        }

        if (Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.Space))
        {
            shootCommand.Execute();
        }

        // pause button
        if (Input.GetKeyDown(KeyCode.F))
        {
            pauseCommand.Execute();
        }
        // keep restart if needed
        if (Input.GetKeyDown(KeyCode.R))
        {
            restartCommand.Execute();
        }
    }

    public void TransitionToState(IGameState newState)
    {
        if (currentState != null)
        {
            currentState.Exit(this);
        }
        currentState = newState;
        currentState.Enter(this);
    }

    public bool IsInPlayingState()
    {
        return currentState == playingState;
    }

    public void EnemyReachedPlayer()
    {
        enemiesReachedPlayerCount++;
        Debug.Log("An enemy reached the player! Total: " + enemiesReachedPlayerCount + "/3");

        if (enemiesReachedPlayerCount >= 3)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        TransitionToState(gameOverState);
    }

    //factories for everything that needs pooled
    public GameObject FactorySpawnBullet(Vector3 pos, Quaternion rot)
    {
        for (int i = 0; i < bulletPool.Count; i++)
        {
            if (!bulletPool[i].activeInHierarchy)
            {
                bulletPool[i].transform.position = pos;
                bulletPool[i].transform.rotation = rot;
                bulletPool[i].SetActive(true);
                return bulletPool[i];
            }
        }
        GameObject newB = Instantiate(bulletPrefab, pos, rot);
        bulletPool.Add(newB);
        return newB;
    }

    public void FactoryReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public GameObject FactorySpawnEnemy(Vector3 pos, Quaternion rot)
    {
        for (int i = 0; i < enemyPool.Count; i++)
        {
            if (!enemyPool[i].activeInHierarchy)
            {
                enemyPool[i].transform.position = pos;
                enemyPool[i].transform.rotation = rot;
                enemyPool[i].transform.localScale = Vector3.one;
                enemyPool[i].SetActive(true);
                return enemyPool[i];
            }
        }
        GameObject newE = Instantiate(enemyPrefab, pos, rot);
        enemyPool.Add(newE);
        return newE;
    }

    public void FactoryReturnEnemy(GameObject enemy)
    {
        enemy.SetActive(false);
    }

    public void FactorySpawnExplosion(Vector3 pos)
    {
        for (int i = 0; i < explosionPool.Count; i++)
        {
            // null check so unity doesnt throw a fit again istg
            if (explosionPool[i] != null && !explosionPool[i].activeInHierarchy)
            {
                explosionPool[i].transform.position = pos;
                explosionPool[i].SetActive(true);
                return;
            }
        }

        GameObject newEx = Instantiate(explosionPrefab, pos, Quaternion.identity);
        explosionPool.Add(newEx);
    }

    public void FactoryReturnExplosion(GameObject explosion)
    {
        explosion.SetActive(false);
    }

    //starter
    public void PerformShoot()
    {
        if (currentState == playingState && playerFirePoint != null)
        {
            FactorySpawnBullet(playerFirePoint.position, playerFirePoint.rotation);
        }
    }

    public void TogglePause()
    {
        if (currentState == playingState)
        {
            TransitionToState(pausedState);
        }
        else if (currentState == pausedState)
        {
            TransitionToState(playingState);
        }
    }

    public void PerformRestart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}



public interface IGameState
{
    void Enter(GameController_Messy controller);
    void Tick(GameController_Messy controller);
    void Exit(GameController_Messy controller);
}

public class PlayingState : IGameState
{
    public void Enter(GameController_Messy controller) => Time.timeScale = 1f;
    public void Tick(GameController_Messy controller) { }
    public void Exit(GameController_Messy controller) { }
}

public class PausedState : IGameState
{
    public void Enter(GameController_Messy controller)
    {
        Time.timeScale = 0f;
        Debug.Log("Paused"); // print
    }
    public void Tick(GameController_Messy controller) { }
    public void Exit(GameController_Messy controller) { }
}

public class GameOverState : IGameState
{
    public void Enter(GameController_Messy controller)
    {
        Time.timeScale = 0f;
        Debug.Log("Game over"); // print
    }
    public void Tick(GameController_Messy controller) { }
    public void Exit(GameController_Messy controller) { }
}

public interface ICommand
{
    void Execute();
}

public class ShootCommand : ICommand
{
    private GameController_Messy gc;
    public ShootCommand(GameController_Messy controller) { gc = controller; }
    public void Execute() { gc.PerformShoot(); }
}

public class PauseCommand : ICommand
{
    private GameController_Messy gc;
    public PauseCommand(GameController_Messy controller) { gc = controller; }
    public void Execute() { gc.TogglePause(); }
}

public class RestartCommand : ICommand
{
    private GameController_Messy gc;
    public RestartCommand(GameController_Messy controller) { gc = controller; }
    public void Execute() { gc.PerformRestart(); }
}