using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlideshowManager : MonoBehaviour
{
    public static int x = 0;
    static int page = 0;
    static int pageCount = 16;
    GameObject slide;
    // Start is called before the first frame update
    void Start()
    {
        slide = GameObject.Find("Slide");
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void updatePage(int i)
    {
        page = page + i;
        if (page > pageCount)
        {
            page = 0;
        }
        else if(page < 0)
        {
            page = pageCount;
        }
        slide.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Slides/Slide" + page);
    }
    public void close()
    {
        page = 0;
        updatePage(0);
        string s = x == 0 ? "Title" : "SampleScene";
        SceneManager.LoadScene(s);
    }
}
