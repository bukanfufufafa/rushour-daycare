using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class settingsec : MonoBehaviour
{
    public GameObject audiosec = null;
    public GameObject controlsec = null;
   
    
    // Start is called before the first frame update
    void Start()
    {
        audiosec.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void audio()
    {
        audiosec.SetActive(true);
        controlsec.SetActive(false);
    }
    public void control()
    {
        audiosec.SetActive(false);
        controlsec.SetActive(true);
    }

    public void exit()
    {
        Application.Quit();
    }
}
