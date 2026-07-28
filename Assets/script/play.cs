using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayMenuController : MonoBehaviour
{
    [System.Serializable]
    public class Submenu
    {
        public string name;
        public RectTransform panel;
        public Vector3 defaultPosition;
        public Vector3 targetPosition;
        public Image button;
    }

    [Header("Main Panels")]
    public RectTransform panelMenu;
    public RectTransform panelPlay;

    [Header("Panel Posisi")]
    public Vector3 playTargetPosition;
    public Vector3 menuTargetPosition;

    [Header("Submenus")]
    public List<Submenu> submenus;

    [Header("Tombol Back")]
    public Button backButton;
    public Image backButtonImage;
    public Color defaultButtonColor = Color.white;
    public Color selectedButtonColor = Color.yellow;

    private Submenu currentSubmenu;

    void Start()
    {
        // Simpan posisi awal semua submenu
        foreach (var submenu in submenus)
        {
            submenu.defaultPosition = submenu.panel.anchoredPosition;
        }

        // Sembunyikan semua submenu di awal
        HideAllSubmenus();

        // Tombol back nonaktif dulu
        if (backButton != null)
            backButton.gameObject.SetActive(false);
    }

    void HideAllSubmenus()
    {
        foreach (var submenu in submenus)
        {
            submenu.panel.anchoredPosition = submenu.defaultPosition;
        }
    }

    public void OnClickSubmenu(string submenuName)
    {
        Submenu selected = submenus.Find(s => s.name == submenuName);
        if (selected == null) return;

        // Simpan yang aktif
        currentSubmenu = selected;

        // Pindah ke posisi target
        panelMenu.anchoredPosition = menuTargetPosition;
        panelPlay.anchoredPosition = playTargetPosition;
        selected.panel.anchoredPosition = selected.targetPosition;

        // Ubah warna tombol yang diklik
        foreach (var submenu in submenus)
        {
            submenu.button.color = (submenu == selected) ? selectedButtonColor : defaultButtonColor;
        }

        // Tampilkan tombol back
        if (backButton != null)
            backButton.gameObject.SetActive(true);
    }

    public void OnClickBack()
    {
        if (currentSubmenu != null)
        {
            currentSubmenu.panel.anchoredPosition = currentSubmenu.defaultPosition;
            currentSubmenu.button.color = defaultButtonColor;
            currentSubmenu = null;
        }

        panelMenu.anchoredPosition = menuTargetPosition;
        panelPlay.anchoredPosition = playTargetPosition;

        if (backButton != null)
            backButton.gameObject.SetActive(false);
    }
}
