using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void quit()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    public void newGame()
    {
        SceneManager.LoadScene("SampleScene");
        ClickScript.doRegenerate();
    }
    public void help(int i)
    {
        SceneManager.LoadScene("Help");
        SlideshowManager.x = i;
    }
}
