using UnityEngine;
using TMPro;

public class PlayerTextUI : MonoBehaviour
{
    public Transform target;                 // Player target
    public Vector3 offset = new Vector3(0, 2f, 0); // posisi di atas player
    public TextMeshProUGUI textUI;           // teks TMP di Canvas World Space

    void Update()
    {
        if (target == null || textUI == null) return;

        // Selalu posisikan di atas player
        transform.position = target.position + offset;

        // Selalu hadap ke kamera
        transform.forward = Camera.main.transform.forward;
    }

    // fungsi untuk ubah teks
    public void SetText(string newText)
    {
        if (textUI != null)
            textUI.text = newText;
    }
}
