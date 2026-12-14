using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SettingsMenu : MonoBehaviour
{
    [Header("Screens")]
    public GameObject titleScreen;
    public GameObject settingsScreen;
    public TMP_FontAsset menuFont;

    [Header("Appearance")]
    public Color gold = new Color(0.94f, 0.79f, 0.60f);
    public float fadeDuration = 0.6f;

    private CanvasGroup canvasGroup;

    private Slider musicSlider;
    private Slider sfxSlider;

    private TMP_Text musicPercentage;
    private TMP_Text sfxPercentage;

    private bool transitioning;

    private void Start()
    {
        canvasGroup = settingsScreen.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = settingsScreen.AddComponent<CanvasGroup>();

        BuildSettingsButton();
        BuildSettingsScreen();

        settingsScreen.SetActive(false);
    }

    private void BuildSettingsButton()
    {
        Button button = CreateButton(
            "SettingsButton",
            titleScreen.transform,
            new Vector2(0.94f, 0.90f),
            new Vector2(90, 90)
        );

        // Draw a gear without needing an image or special font.

        for (int i = 0; i < 8; i++)
        {
            float angle = i * 45f;

            RectTransform tooth = CreateImage(
                "GearTooth",
                button.transform,
                new Vector2(0.5f, 0.5f),
                new Vector2(14, 24),
                gold
            );

            float radians = angle * Mathf.Deg2Rad;

            tooth.anchoredPosition = new Vector2(
                -Mathf.Sin(radians),
                Mathf.Cos(radians)
            ) * 27f;

            tooth.localRotation =
                Quaternion.Euler(0f, 0f, angle);
        }

        RectTransform outer = CreateImage(
            "GearBody",
            button.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(48, 48),
            gold
        );

        outer.localRotation =
            Quaternion.Euler(0f, 0f, 45f);

        CreateImage(
            "GearCenter",
            button.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(20, 20),
            new Color(0.05f, 0.03f, 0.04f)
        );

        button.onClick.AddListener(OpenSettings);
    }

    private void BuildSettingsScreen()
    {
        Transform parent = settingsScreen.transform;

        CreateText(
            "Settings",
            parent,
            new Vector2(0.5f, 0.85f),
            new Vector2(1000, 100),
            64
        );

        CreateDivider(0.75f);

        CreateText(
            "Music Volume",
            parent,
            new Vector2(0.5f, 0.64f),
            new Vector2(900, 70),
            42
        );

        musicSlider = CreateSlider(
            "MusicSlider", 0.55f
        );

        musicPercentage = CreateText(
            "100%",
            parent,
            new Vector2(0.76f, 0.55f),
            new Vector2(150, 60),
            30
        );

        CreateText(
            "Sound Effects Volume",
            parent,
            new Vector2(0.5f, 0.43f),
            new Vector2(1000, 70),
            42
        );

        sfxSlider = CreateSlider(
            "SFXSlider", 0.34f
        );

        sfxPercentage = CreateText(
            "100%",
            parent,
            new Vector2(0.76f, 0.34f),
            new Vector2(150, 60),
            30
        );

        CreateDivider(0.22f);

        Button backButton = CreateButton(
            "BackButton",
            parent,
            new Vector2(0.5f, 0.13f),
            new Vector2(300, 75)
        );

        CreateText(
            "< Back",
            backButton.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(300, 75),
            32
        );

        backButton.onClick.AddListener(CloseSettings);

        musicSlider.onValueChanged.AddListener(
            ChangeMusicVolume
        );

        sfxSlider.onValueChanged.AddListener(
            ChangeSFXVolume
        );
    }

    private Slider CreateSlider(string objectName, float y)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Slider)
        );

        obj.transform.SetParent(
            settingsScreen.transform, false
        );

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, y);
        rect.anchorMax = rect.anchorMin;
        rect.sizeDelta = new Vector2(700, 55);
        rect.anchoredPosition = Vector2.zero;

        RectTransform background = CreateImage(
            "Background",
            obj.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(700, 12),
            new Color(0.23f, 0.18f, 0.20f)
        );

        background.GetComponent<Image>().raycastTarget = true;

        RectTransform fillArea = CreateArea(
            "FillArea", obj.transform, 20f
        );

        RectTransform fill = CreateImage(
            "Fill",
            fillArea,
            new Vector2(0.5f, 0.5f),
            new Vector2(0, 12),
            gold
        );

        RectTransform handleArea = CreateArea(
            "HandleArea", obj.transform, 20f
        );

        RectTransform handle = CreateImage(
            "Handle",
            handleArea,
            new Vector2(0.5f, 0.5f),
            new Vector2(30, 40),
            gold
        );

        Image handleImage = handle.GetComponent<Image>();
        handleImage.raycastTarget = true;

        Slider slider = obj.GetComponent<Slider>();

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.direction = Slider.Direction.LeftToRight;

        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;

        slider.SetValueWithoutNotify(1f);

        return slider;
    }

    private RectTransform CreateArea(
        string objectName,
        Transform parent,
        float inset)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;

        rect.offsetMin = new Vector2(inset, 0f);
        rect.offsetMax = new Vector2(-inset, 0f);

        return rect;
    }

    private RectTransform CreateImage(
        string objectName,
        Transform parent,
        Vector2 anchor,
        Vector2 size,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        Image image = obj.GetComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    private TMP_Text CreateText(
        string content,
        Transform parent,
        Vector2 anchor,
        Vector2 size,
        float fontSize)
    {
        GameObject obj = new GameObject(
            content,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        TMP_Text label = obj.GetComponent<TMP_Text>();

        if (menuFont != null)
            label.font = menuFont;

        label.text = content;
        label.fontSize = fontSize;
        label.color = gold;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;

        return label;
    }

    private Button CreateButton(
        string objectName,
        Transform parent,
        Vector2 anchor,
        Vector2 size)
    {
        RectTransform rect = CreateImage(
            objectName,
            parent,
            anchor,
            size,
            new Color(0.15f, 0.10f, 0.12f, 0.85f)
        );

        Image image = rect.GetComponent<Image>();
        image.raycastTarget = true;

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;

        colors.normalColor = Color.white;
        colors.highlightedColor =
            new Color(1f, 0.8f, 0.5f);

        colors.pressedColor =
            new Color(0.7f, 0.5f, 0.3f);

        button.colors = colors;

        return button;
    }

    private void CreateDivider(float y)
    {
        CreateImage(
            "Divider",
            settingsScreen.transform,
            new Vector2(0.5f, y),
            new Vector2(650, 2),
            gold * 0.6f
        );
    }

    public void OpenSettings()
    {
        if (transitioning)
            return;

        float music = PlayerPrefs.GetFloat(
            "MusicVolume", 1f
        );

        float sfx = PlayerPrefs.GetFloat(
            "SFXVolume", 1f
        );

        if (AudioManager.Instance != null)
        {
            music = AudioManager.Instance.MusicVolume;
            sfx = AudioManager.Instance.SFXVolume;
        }

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        musicPercentage.text =
            Mathf.RoundToInt(music * 100f) + "%";

        sfxPercentage.text =
            Mathf.RoundToInt(sfx * 100f) + "%";

        titleScreen.SetActive(false);
        settingsScreen.SetActive(true);

        StartCoroutine(Fade(0f, 1f));
    }

    private void ChangeMusicVolume(float value)
    {
        musicPercentage.text =
            Mathf.RoundToInt(value * 100f) + "%";

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);

            AudioManager.Instance.SetAmbienceMuted(
                value <= 0f
            );
        }
        else
        {
            PlayerPrefs.SetFloat("MusicVolume", value);

            PlayerPrefs.SetInt(
                "AmbienceMuted", value <= 0f ? 1 : 0
            );

            PlayerPrefs.Save();
        }
    }

    private void ChangeSFXVolume(float value)
    {
        sfxPercentage.text =
            Mathf.RoundToInt(value * 100f) + "%";

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);

            AudioManager.Instance.SetSFXMuted(
                value <= 0f
            );
        }
        else
        {
            PlayerPrefs.SetFloat("SFXVolume", value);

            PlayerPrefs.SetInt(
                "SFXMuted", value <= 0f ? 1 : 0
            );

            PlayerPrefs.Save();
        }
    }

    public void CloseSettings()
    {
        if (!transitioning)
            StartCoroutine(ReturnToTitle());
    }

    private IEnumerator ReturnToTitle()
    {
        yield return StartCoroutine(Fade(1f, 0f));

        settingsScreen.SetActive(false);
        titleScreen.SetActive(true);
    }

    private IEnumerator Fade(float from, float to)
    {
        transitioning = true;

        canvasGroup.alpha = from;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                from,
                to,
                Mathf.Clamp01(timer / fadeDuration)
            );

            yield return null;
        }

        canvasGroup.alpha = to;
        canvasGroup.interactable = to > 0f;
        canvasGroup.blocksRaycasts = to > 0f;

        transitioning = false;
    }
}