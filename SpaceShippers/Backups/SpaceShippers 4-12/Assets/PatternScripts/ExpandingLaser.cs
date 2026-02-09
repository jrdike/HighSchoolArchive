using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpandingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    static bool scaleIt = false;
    static bool grow = false;
    static float scaleFactor = 0;
    GameObject laser;
    Vector2 start = new Vector2(0, 0);
    float scaleFactorConstant = 1;
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaser0");
    }

    // Update is called once per frame
    void Update()
    {
        
        float tempScaleFactor = scaleFactor / 3.0f;
        if (doIt)
        {
            if (timer <= 0)
            {
                r = Random.Range(0, 2);
                MissionOperator.telegraphs[r].SetActive(true);
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                MissionOperator.telegraphs[r].SetActive(false);
                doIt2 = true;
                timer = 0;
            }
            else
            {
                timer = timer + Time.deltaTime;
            }
        }
        else if (doIt2)
        {
            if (r == 0)
            {
                laser.transform.localPosition = new Vector3(0, 7);
            }
            else
            {
                laser.transform.localPosition = new Vector3(0, -7);
            }
            scaleFactor = (laser.transform.localPosition.y / 7) * (GlobalValues.projectileSpeed / 18f);
            laser.transform.localScale = new Vector3((laser.transform.localPosition.y / 7), (laser.transform.localPosition.y / 7), 1);
            start = laser.transform.localPosition;
            doIt2 = false;
            scaleIt = true;
        }
        else if(scaleIt)
        {
            scaleFactor = GlobalValues.projectileSpeed / 18f * (start.y / 7);
            Vector2 scale = laser.transform.localScale;
            scale.y = scale.y + scaleFactor;
            if (Mathf.Abs(scale.y) > 14)
            {
                Vector2 pos = laser.transform.localPosition;
                laser.transform.localPosition = pos;
                scale.y = (-scale.y / Mathf.Abs(scale.y)) * 14;
                pos.y = -pos.y;
                laser.transform.localPosition = pos;
                scaleIt = false;
                grow = true;
            }
            laser.transform.localScale = scale;
            if (Mathf.Abs(scale.y) < 1)
            {
                laser.transform.localScale = new Vector3(1, 1, 1);
                scaleIt = false;
                MissionOperator.noPattern = true;
            }
        }
        else if (grow)
        {
            scaleFactor = GlobalValues.projectileSpeed / 18f * (start.y / 7);
            Vector2 scale = laser.transform.localScale;
            scale.x = scale.x + tempScaleFactor;
            laser.transform.localScale = scale;
            if(Mathf.Abs(scale.x) > 7)
            {
                laser.transform.localScale = new Vector3(7, scale.y, 1);
                grow = false;
                scaleIt = true;
            }
        }
    }
}
