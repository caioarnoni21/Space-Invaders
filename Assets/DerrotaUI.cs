using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class DerrotaUIBootstrap
{
    private static bool registered;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        if (registered) return;
        registered = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
        BuildIfNeeded(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BuildIfNeeded(scene);
    }

    private static void BuildIfNeeded(Scene scene)
    {
        if (scene.name != "Derrota") return;
        if (GameObject.Find("DerrotaUIRoot") != null) return;

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("HUDCanvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject root = new GameObject("DerrotaUIRoot", typeof(RectTransform));
        root.transform.SetParent(canvas.transform, false);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = new Vector2(0.5f, 0.5f);
        rootRect.pivot = new Vector2(0.5f, 0.5f);
        rootRect.sizeDelta = new Vector2(900f, 420f);
        rootRect.anchoredPosition = Vector2.zero;

        VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.spacing = 22f;
        layout.padding = new RectOffset(20, 20, 20, 20);

        GameObject titleObject = new GameObject("DefeatTitle", typeof(RectTransform));
        titleObject.transform.SetParent(root.transform, false);
        Text title = titleObject.AddComponent<Text>();
        title.font = font;
        title.text = "VOCÊ PERDEU";
        title.fontSize = 64;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        title.raycastTarget = false;
        LayoutElement titleLayout = titleObject.AddComponent<LayoutElement>();
        titleLayout.preferredWidth = 860f;
        titleLayout.preferredHeight = 120f;

        GameObject scoreObject = new GameObject("DefeatScore", typeof(RectTransform));
        scoreObject.transform.SetParent(root.transform, false);
        Text scoreText = scoreObject.AddComponent<Text>();
        scoreText.font = font;
        scoreText.fontSize = 36;
        scoreText.alignment = TextAnchor.MiddleCenter;
        scoreText.color = Color.white;
        scoreText.raycastTarget = false;
        int finalScore = gameManager.instance != null ? gameManager.instance.score : 0;
        scoreText.text = "SCORE OBTIDO: " + finalScore;
        LayoutElement scoreLayout = scoreObject.AddComponent<LayoutElement>();
        scoreLayout.preferredWidth = 860f;
        scoreLayout.preferredHeight = 80f;

        GameObject buttonObject = new GameObject("RestartButton", typeof(RectTransform));
        buttonObject.transform.SetParent(root.transform, false);
        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(0.65f, 0.15f, 0.15f, 1f);
        Button restartButton = buttonObject.AddComponent<Button>();
        restartButton.targetGraphic = buttonImage;
        restartButton.onClick.AddListener(RestartGame);
        LayoutElement buttonLayout = buttonObject.AddComponent<LayoutElement>();
        buttonLayout.preferredWidth = 260f;
        buttonLayout.preferredHeight = 70f;

        GameObject labelObject = new GameObject("Label", typeof(RectTransform));
        labelObject.transform.SetParent(buttonObject.transform, false);
        Text label = labelObject.AddComponent<Text>();
        label.font = font;
        label.text = "RESTART";
        label.fontSize = 30;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;

        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
    }

    private static void RestartGame()
    {
        if (gameManager.instance != null)
        {
            gameManager.instance.ResetarPartida();
        }

        SceneManager.LoadScene("Level1");
    }
}
