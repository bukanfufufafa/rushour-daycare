using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pausetting : MonoBehaviour
{
    public GameObject audio;
    public GameObject control;
    public GameObject pausepanel;
    public bool paused = false;
    public GameObject gameover;
    public string firstlevel;
    
    // Start is called before the first frame update
    void Start()
    {
       
        pausepanel.SetActive(false);
        audio.SetActive(true);
        control.SetActive(false);  
        Time.timeScale = 1.0f;
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
           
            // kalau gameover UI aktif, abaikan ESC
            if (gameover.activeSelf)
            {
                return;
            }

            if (paused == false)
            {
                
                paused = true;
                pausepanel.SetActive(true);
                audio.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                
                resume();
            }
        }
        
    }

   

    public void restart()
    {
        Time.timeScale = 1f; // pastikan waktu normal sebelum restart
        DestroyAll();
        SceneManager.LoadScene(firstlevel);
        
    }

    public void DestroyByTag(string tag)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objs)
        {
            Destroy(obj);
        }
    }

    public void DestroyAll()
    {
        DestroyByTag("Currency");
        DestroyByTag("furniturelevel");
    }
    public void mainmenu()
    {
        Time.timeScale = 1f; // pastikan waktu normal
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void audiopanel()
    {
        audio.SetActive (true);
        control.SetActive (false);

    }

    public void controlpanel()
    {
        audio.SetActive(false);
        control.SetActive(true);
    }

    public void resume()
    {
       
        pausepanel.SetActive(false);
        paused = false;
        control.SetActive(false);
        audio.SetActive(false);
        Time.timeScale = 1.0f;
    }

   
}
