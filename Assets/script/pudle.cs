using UnityEngine;

public class Puddle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Ambil komponen slip controller dari objek yang terkena trigger
        var slipController = other.GetComponent<PlayerSlipController>();
        if (slipController != null)
        {
            slipController.TriggerSlip();
        }
    }
}

