using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StraightLaser : MonoBehaviour
{
    public static bool doIt = false;
    static bool doIt2 = false;
    double timer = 0;
    int r = 0;
    static bool y = false;
    static bool x = false;
    static float scaleFactor = 0;
    GameObject laser;
    bool going = false;
    Vector2 start = new Vector2(0, 0);
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("Laser");
    }

    // Update is called once per frame
    void Update()
    {
        if (doIt)
        {
            if (timer <= 0)
            {
                r = Random.Range(0, 4);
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
                laser.transform.localPosition = new Vector3(-1, 7);
                y = true;
            }
            else if (r == 1)
            {
                laser.transform.localPosition = new Vector3(-1, -7);
                y = true;
            }
            else if (r == 2)
            {
                laser.transform.localPosition = new Vector3(7, 1);
                x = true;
            }
            else
            {
                laser.transform.localPosition = new Vector3(-7, 1);
                x = true;
            }
            if (y)
            {
                scaleFactor = (laser.transform.localPosition.y / 7) * (GlobalValues.projectileSpeed / 18f);
                laser.transform.localScale = new Vector3(1, (laser.transform.localPosition.y / 7), 1);
            }
            else if (x)
            {
                scaleFactor = (laser.transform.localPosition.x / -7) * (GlobalValues.projectileSpeed / 18f);
                laser.transform.localScale = new Vector3((laser.transform.localPosition.x / -7), 1, 1);
            }
            else
            {
                scaleFactor = 0;
            }
            start = laser.transform.localPosition;
            doIt2 = false;
            going = true;
        }
        else if(going)
        {
            
            if (y)
            {
                scaleFactor = (start.y / 7) * (GlobalValues.projectileSpeed / 18f);
            }
            else if (x)
            {
                scaleFactor = (start.x / -7) * (GlobalValues.projectileSpeed / 18f);
            }
            Vector2 scale = laser.transform.localScale;
            if (x)
            {
                scale.x = scale.x + scaleFactor;
            }
            else if (y)
            {
                scale.y = scale.y + scaleFactor;
            }
            if (Mathf.Abs(scale.x) > 14 || Mathf.Abs(scale.y) > 14)
            {
                Vector2 pos = laser.transform.localPosition;
                laser.transform.localPosition = pos;
                if (x)
                {
                    scale.x = (-scale.x / Mathf.Abs(scale.x)) * 14;
                    pos.x = -pos.x;
                }
                else if (y)
                {
                    scale.y = (-scale.y / Mathf.Abs(scale.y)) * 14;
                    pos.y = -pos.y;
                }
                laser.transform.localPosition = pos;
            }
            laser.transform.localScale = scale;
            if (Mathf.Abs(scale.x) < 1 ||  Mathf.Abs(scale.y) < 1)
            {
                laser.transform.localScale = new Vector3(1, 1, 1);
                x = false;
                y = false;
                going = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
