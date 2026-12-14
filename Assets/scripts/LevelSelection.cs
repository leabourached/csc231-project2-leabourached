using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelSelection : MonoBehaviour
{
    [Header("Screens")]
    public GameObject titleScreen;
    public GameObject levelSelectionScreen;
    public TMP_FontAsset menuFont;

    [Header("Appearance")]
    public Color unlockedColor = new Color(0.94f, 0.79f, 0.60f);
    public Color lockedColor = new Color(0.38f, 0.33f, 0.37f);
    public float fadeDuration = 0.6f;

    [Header("Scene Names")]
    public string level1Scene = "Level 1";
    public string level2Scene = "Level2";
    public string level3Scene = "Level3";

    private CanvasGroup canvasGroup;
    private bool transitioning;

    private Button[] levelButtons = new Button[3];
    private TMP_Text[] levelTitles = new TMP_Text[3];
    private TMP_Text[] levelStatus = new TMP_Text[3];

    private void Start()
    {
        Time.timeScale = 1f;

        canvasGroup =
            levelSelectionScreen.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup =
                levelSelectionScreen.AddComponent<CanvasGroup>();

        BuildMenu();

        levelSelectionScreen.SetActive(false);
        titleScreen.SetActive(true);
    }

    private void BuildMenu()
    {
        CreateText(
            "Select Level",
            new Vector2(0.5f, 0.86f),
            new Vector2(1200, 100),
            64,
            unlockedColor
        );

        CreateLine(0.78f);

        string[] names =
        {
            "The Fading Forest",
            "The Forgotten Sanctuary",
            "The Heart of the Forest"
        };

        string[] numbers =
        {
            "L E V E L   I",
            "L E V E L   I I",
            "L E V E L   I I I"
        };

        for (int i = 0; i < 3; i++)
        {
            int level = i + 1;
            float y = 0.65f - i * 0.20f;

            levelButtons[i] = CreateButton(
                "Level" + level + "Button",
                new Vector2(0.5f, y),
                new Vector2(1200, 175)
            );

            Transform parent = levelButtons[i].transform;

            CreateText(
                numbers[i],
                new Vector2(0.5f, 0.82f),
                new Vector2(1000, 40),
                25,
                unlockedColor,
                parent
            );

            levelTitles[i] = CreateText(
                names[i],
                new Vector2(0.5f, 0.48f),
                new Vector2(1150, 70),
                48,
                unlockedColor,
                parent
            );

            levelStatus[i] = CreateText(
                "",
                new Vector2(0.5f, 0.12f),
                new Vector2(1000, 40),
                23,
                unlockedColor,
                parent
            );

            levelButtons[i].onClick.AddListener(
                () => SelectLevel(level)
            );
        }

        CreateLine(0.16f);

        Button backButton = CreateButton(
            "BackButton",
            new Vector2(0.5f, 0.09f),
            new Vector2(300, 75)
        );

        CreateText(
            "< Back",
            new Vector2(0.5f, 0.5f),
            new Vector2(300, 75),
            32,
            unlockedColor,
            backButton.transform
        );

        backButton.onClick.AddListener(GoBack);
    }

    private TMP_Text CreateText(
        string content,
        Vector2 anchor,
        Vector2 size,
        float fontSize,
        Color color,
        Transform parent = null)
    {
        GameObject obj = new GameObject(
            content,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(
            parent == null
                ? levelSelectionScreen.transform
                : parent,
            false
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        TMP_Text label = obj.GetComponent<TMP_Text>();

        if (menuFont != null)
            label.font = menuFont;

        label.text = content;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;

        return label;
    }

    private Button CreateButton(
        string objectName,
        Vector2 anchor,
        Vector2 size)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(
            levelSelectionScreen.transform,
            false
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.025f);

        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;

        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.8f, 0.5f);
        colors.pressedColor = new Color(0.7f, 0.5f, 0.3f);
        colors.disabledColor = new Color(0.4f, 0.4f, 0.4f);

        button.colors = colors;

        return button;
    }

    private void CreateLine(float y)
    {
        GameObject obj = new GameObject(
            "Divider",
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(
            levelSelectionScreen.transform,
            false
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, y);
        rect.anchorMax = rect.anchorMin;
        rect.sizeDelta = new Vector2(650, 2);
        rect.anchoredPosition = Vector2.zero;

        Image image = obj.GetComponent<Image>();
        image.color = unlockedColor * 0.6f;
        image.raycastTarget = false;
    }

    public void OpenLevelSelection()
    {
        if (transitioning)
            return;

        RefreshLevels();

        titleScreen.SetActive(false);
        levelSelectionScreen.SetActive(true);

        StartCoroutine(FadeIn());
    }

    private void RefreshLevels()
    {
        int highestUnlocked =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        for (int i = 0; i < 3; i++)
        {
            int level = i + 1;

            bool unlocked = level <= highestUnlocked;

            bool completed =
                PlayerPrefs.GetInt(
                    "LevelCompleted_" + level, 0
                ) == 1;

            levelButtons[i].interactable = unlocked;

            Color color =
                unlocked ? unlockedColor : lockedColor;

            foreach (TMP_Text label in
                levelButtons[i].GetComponentsInChildren<TMP_Text>())
            {
                label.color = color;
            }

            levelStatus[i].text = !unlocked
                ? "Locked"
                : completed
                    ? "Completed"
                    : "Play";
        }
    }

    private IEnumerator FadeIn()
    {
        transitioning = true;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            canvasGroup.alpha =
                Mathf.Clamp01(timer / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        transitioning = false;
    }

    public void GoBack()
    {
        if (!transitioning)
            StartCoroutine(FadeBack());
    }

    private IEnumerator FadeBack()
    {
        yield return StartCoroutine(FadeOut());

        levelSelectionScreen.SetActive(false);
        titleScreen.SetActive(true);

        transitioning = false;
    }

    public void SelectLevel(int level)
    {
        if (transitioning || level < 1 || level > 3)
            return;

        int highestUnlocked =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        if (level > highestUnlocked)
            return;

        string sceneName = level == 1
            ? level1Scene
            : level == 2
                ? level2Scene
                : level3Scene;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene not found: " + sceneName);
            return;
        }

        StartCoroutine(LoadLevel(sceneName));
    }

    private IEnumerator LoadLevel(string sceneName)
    {
        yield return StartCoroutine(FadeOut());

        ShrineCheckpoint.ResetProgress();
        DialogueTrigger.ResetAllTriggers();

        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeOut()
    {
        transitioning = true;
        canvasGroup.interactable = false;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            canvasGroup.alpha =
                1f - Mathf.Clamp01(timer / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}