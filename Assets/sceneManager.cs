using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneManager : MonoBehaviour
{
    private bool sceneChanged = false;
    private static bool bootstrapped;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (bootstrapped) return;
        bootstrapped = true;
        SceneManager.sceneLoaded += EnsureManagerOnScene;
        EnsureManagerOnScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void EnsureManagerOnScene(Scene scene, LoadSceneMode mode)
    {
        if (Object.FindAnyObjectByType<sceneManager>() != null) return;
        new GameObject("SceneManagerRuntime").AddComponent<sceneManager>();
    }

    void Update()
    {
        if (sceneChanged) return;

        Scene scene = SceneManager.GetActiveScene();
        int aliveEnemies = GetAliveEnemiesCount();

        if (gameManager.instance != null && gameManager.instance.vidas <= 0)
        {
            ChangeScene("Derrota");
            return;
        }

        if (scene.name == "Level1" && aliveEnemies == 0)
        {
            ChangeScene("Level2");
            return;
        }

        if (scene.name == "Level2" && aliveEnemies == 0)
        {
            ChangeScene("Vitoria");
            return;
        }
    }

    private int GetAliveEnemiesCount()
    {
        alienControl[] enemiesByScript = Object.FindObjectsByType<alienControl>(FindObjectsSortMode.None);
        if (enemiesByScript.Length > 0) return enemiesByScript.Length;

        GameObject[] enemiesByTag = GameObject.FindGameObjectsWithTag("Enemy");
        return enemiesByTag.Length;
    }

    private void ChangeScene(string sceneName)
    {
        if (sceneChanged) return;
        sceneChanged = true;
        SceneManager.LoadScene(sceneName);
    }

    public static void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadDerrota()
    {
        LoadScene("Derrota");
    }

    public void LoadVitoria()
    {
        LoadScene("Vitoria");
    }

    public void LoadNextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}
