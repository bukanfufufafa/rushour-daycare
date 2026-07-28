using UnityEngine;
using UnityEngine.UI;
using TMPro; // Jika pakai TextMeshPro, jika tidak pakai ini bisa hapus

public class MainMenuUI : MonoBehaviour
{
    [Header("Submenu Panels")]
    public RectTransform panelPlay;
    public RectTransform panelCharacter;
    public RectTransform panelSettings;
    public RectTransform panelCredit;

    [Header("Tombol Menu")]
    public Image buttonPlay;
    public Image buttonCharacter;
    public Image buttonSettings;
    public Image buttonCredit;
    public Image buttonQuit;

    [Header("Text Button")]
    public TMP_Text textPlay;
    public TMP_Text textCharacter;
    public TMP_Text textSettings;
    public TMP_Text textCredit;
    public TMP_Text textQuit;

    [Header("Warna Tombol")]
    public Color normalColor = Color.white;
    public Color activeColor = new Color(1f, 0.9f, 0.5f); // pastel
    public Color normalTextColor = Color.black;
    public Color activeTextColor = new Color(0.3f, 0f, 0f); // coklat gelap

    [Header("Durasi Gerakan")]
    public float moveDuration = 0.5f;

    [Header("Target Positions")]
    public Vector3 playTarget = new Vector3(3.000001f, -22.00001f, 0f);
    public Vector3 settingsTarget = new Vector3(-3f, -108f, 0f);
    public Vector3 creditTarget = new Vector3(0f, -129f, 0f);
    public Vector3 characterTarget = Vector3.zero; // ganti jika perlu

    // posisi awal
    private Vector3 playStartPos;
    private Vector3 settingsStartPos;
    private Vector3 creditStartPos;
    private Vector3 characterStartPos;

    private RectTransform currentActivePanel = null;

    void Start()
    {
        // Simpan posisi awal
        playStartPos = panelPlay.anchoredPosition;
        settingsStartPos = panelSettings.anchoredPosition;
        creditStartPos = panelCredit.anchoredPosition;
        characterStartPos = panelCharacter.anchoredPosition;

        // Nonaktifkan semua panel
        panelPlay.gameObject.SetActive(false);
        panelSettings.gameObject.SetActive(false);
        panelCredit.gameObject.SetActive(false);
        panelCharacter.gameObject.SetActive(false);

        ResetAllButtonVisual();
    }

    public void OnClickPlay()
    {
        if (currentActivePanel != panelPlay)
        {
            ActivatePanel(panelPlay, playTarget);
            ResetOtherPanels(panelPlay);
        }
        SetActiveButton(buttonPlay, textPlay);
    }

    public void OnClickSettings()
    {
        if (currentActivePanel != panelSettings)
        {
            ActivatePanel(panelSettings, settingsTarget);
            ResetOtherPanels(panelSettings);
        }
        SetActiveButton(buttonSettings, textSettings);
    }

    public void OnClickCredit()
    {
        if (currentActivePanel != panelCredit)
        {
            ActivatePanel(panelCredit, creditTarget);
            ResetOtherPanels(panelCredit);
        }
        SetActiveButton(buttonCredit, textCredit);
    }

    public void OnClickCharacter()
    {
        if (currentActivePanel != panelCharacter)
        {
            ActivatePanel(panelCharacter, characterTarget);
            ResetOtherPanels(panelCharacter);
        }
        SetActiveButton(buttonCharacter, textCharacter);
    }

    public void OnClickQuit()
    {
        SetActiveButton(buttonQuit, textQuit);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ActivatePanel(RectTransform targetPanel, Vector3 targetPos)
    {
        targetPanel.gameObject.SetActive(true);
        LeanTween.move(targetPanel, targetPos, moveDuration).setEaseInOutCubic();
        currentActivePanel = targetPanel;
    }

    void ResetOtherPanels(RectTransform excludePanel)
    {
        ResetPanel(panelPlay, playStartPos, excludePanel);
        ResetPanel(panelSettings, settingsStartPos, excludePanel);
        ResetPanel(panelCredit, creditStartPos, excludePanel);
        ResetPanel(panelCharacter, characterStartPos, excludePanel);
    }

    void ResetPanel(RectTransform panel, Vector3 startPos, RectTransform exclude)
    {
        if (panel != exclude && panel.gameObject.activeSelf)
        {
            LeanTween.move(panel, startPos, moveDuration)
                .setEaseInOutCubic()
                .setOnComplete(() => panel.gameObject.SetActive(false));
        }
    }

    void SetActiveButton(Image activeBtn, TMP_Text activeText)
    {
        ResetAllButtonVisual();
        activeBtn.color = activeColor;
        activeText.color = activeTextColor;
    }

    void ResetAllButtonVisual()
    {
        buttonPlay.color = normalColor;
        buttonSettings.color = normalColor;
        buttonCredit.color = normalColor;
        buttonCharacter.color = normalColor;
        buttonQuit.color = normalColor;

        textPlay.color = normalTextColor;
        textSettings.color = normalTextColor;
        textCredit.color = normalTextColor;
        textCharacter.color = normalTextColor;
        textQuit.color = normalTextColor;
    }
}
