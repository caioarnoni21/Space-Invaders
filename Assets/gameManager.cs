using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public static gameManager instance;

    public const int MaxVidas = 3;
    public int vidas = MaxVidas;
    public Text vidasText;
    public int score = 0;
    public int pontosPorInimigo = 10;
    public Text scoreText;
    public float alienBulletDelay = 2.0f;
    private float alienBulletTimer;
    public int totalAliens;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Start is called before the first frame update
    void Start()
    {
        vidas = Mathf.Clamp(vidas, 0, MaxVidas);
        totalAliens = Object.FindObjectsByType<AlienManager>(FindObjectsSortMode.None).Length;
        EnsureLivesTextReference();
        EnsureScoreTextReference();
        UpdateLivesDisplay();
        UpdateScoreDisplay();
        alienBulletTimer = 0f;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Level1" || scene.name == "Level2")
        {
            EnsureLivesTextReference();
            EnsureScoreTextReference();
            UpdateLivesDisplay();
            UpdateScoreDisplay();
        }
        else
        {
            vidasText = null;
            scoreText = null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        alienBulletTimer -= Time.deltaTime;
        if (alienBulletTimer <= 0)
        {
            bool shotFired = ShootAlienBullet();
            alienBulletTimer = shotFired ? alienBulletDelay : 0f;
        }
    }

    public void PerderVidas()
    {
        if (vidas <= 0) return;

        vidas--;
        UpdateLivesDisplay();

        if (vidas <= 0)
        {
            GameOver();
        }
    }

    public void GanharVidas(int quantidade = 1)
    {
        if (quantidade <= 0) return;
        vidas = Mathf.Clamp(vidas + quantidade, 0, MaxVidas);
        UpdateLivesDisplay();
    }

    void UpdateLivesDisplay()
    {
        if (vidasText != null)
        {
            vidasText.text = "Vidas: " + vidas + "/" + MaxVidas;
        }
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public void AdicionarScore(int quantidade)
    {
        if (quantidade <= 0) return;
        score += quantidade;
        UpdateScoreDisplay();
    }

    public void ResetarPartida()
    {
        vidas = MaxVidas;
        score = 0;
        UpdateLivesDisplay();
        UpdateScoreDisplay();
    }

    void EnsureLivesTextReference()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName != "Level1" && sceneName != "Level2")
        {
            vidasText = null;
            scoreText = null;
            return;
        }

        if (vidasText != null) return;

        Text[] texts = Object.FindObjectsByType<Text>(FindObjectsSortMode.None);
        foreach (Text textComponent in texts)
        {
            if (textComponent != null && textComponent.name.ToLower().Contains("vida"))
            {
                vidasText = textComponent;
                break;
            }
        }

        if (vidasText != null) return;

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("HUDCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject livesTextObject = new GameObject("VidasText");
        livesTextObject.transform.SetParent(canvas.transform, false);

        Text createdText = livesTextObject.AddComponent<Text>();
        createdText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        createdText.fontSize = 28;
        createdText.color = Color.white;
        createdText.alignment = TextAnchor.UpperLeft;

        RectTransform rect = createdText.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(20f, -20f);
        rect.sizeDelta = new Vector2(280f, 50f);

        vidasText = createdText;
    }

    void EnsureScoreTextReference()
    {
        if (scoreText != null) return;

        Text[] texts = Object.FindObjectsByType<Text>(FindObjectsSortMode.None);
        foreach (Text textComponent in texts)
        {
            if (textComponent == null) continue;

            string textName = textComponent.name.ToLower();
            if (textName.Contains("score") || textName.Contains("ponto"))
            {
                scoreText = textComponent;
                break;
            }
        }

        if (scoreText != null) return;

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("HUDCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        GameObject scoreTextObject = new GameObject("ScoreText");
        scoreTextObject.transform.SetParent(canvas.transform, false);

        Text createdText = scoreTextObject.AddComponent<Text>();
        createdText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        createdText.fontSize = 28;
        createdText.color = Color.white;
        createdText.alignment = TextAnchor.UpperRight;

        RectTransform rect = createdText.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-20f, -20f);
        rect.sizeDelta = new Vector2(280f, 50f);

        scoreText = createdText;
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        // Carrega a cena de derrota que você acabou de criar
        sceneManager.LoadScene("Derrota");
    }

    public bool ShootAlienBullet()
    {
        AlienManager[] alienManagers = Object.FindObjectsByType<AlienManager>(FindObjectsSortMode.None);
        if (alienManagers.Length > 0)
        {
            AlienManager randomManager = alienManagers[Random.Range(0, alienManagers.Length)];
            if (randomManager.aliens.Count > 0)
            {
                int randomIndex = Random.Range(0, randomManager.aliens.Count);
                alienControl randomAlien = randomManager.aliens[randomIndex];
                randomAlien.Fire();
                return true;
            }
        }

        return false;
    }
}
