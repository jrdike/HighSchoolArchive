using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TripleWideStraightLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    static bool y = false;
    static bool x = false;
    static float scaleFactor = 0;
    GameObject laser;
    GameObject laser1;
    GameObject laser2;
    GameObject field;
    bool going = false;
    Vector2 start = new Vector2(0, 0);
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("Laser");
        laser1 = GameObject.Find("Laser1");
        laser2 = GameObject.Find("Laser2");
        field = GameObject.Find("ProjectileField");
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
            laser1.transform.parent = laser.transform;
            laser2.transform.parent = laser.transform;
            laser1.transform.localScale = new Vector3(1, 1, 1);
            laser2.transform.localScale = new Vector3(1, 1, 1);
            if (r == 0)
            {
                laser.transform.localPosition = new Vector3(-1, 7);
                laser1.transform.localPosition = new Vector3(1.75f, 0);
                laser2.transform.localPosition = new Vector3(-1.75f, 0);
                y = true;
            }
            else if (r == 1)
            {
                laser.transform.localPosition = new Vector3(-1, -7);
                laser1.transform.localPosition = new Vector3(1.75f, 0);
                laser2.transform.localPosition = new Vector3(-1.75f, 0);
                y = true;
            }
            else if (r == 2)
            {
                laser.transform.localPosition = new Vector3(7, 1);
                laser1.transform.localPosition = new Vector3(0, 1.75f);
                laser2.transform.localPosition = new Vector3(0, -1.75f);
                x = true;
            }
            else
            {
                laser.transform.localPosition = new Vector3(-7, 1);
                laser1.transform.localPosition = new Vector3(0, 1.75f);
                laser2.transform.localPosition = new Vector3(0, -1.75f);
                x = true;
            }
            if (y)
            {
                scaleFactor = (laser.transform.localPosition.y / 7) * (GlobalValues.projectileSpeed / 18f);
                laser.transform.localScale = new Vector3(2, (laser.transform.localPosition.y / 7), 1);
            }
            else if (x)
            {
                scaleFactor = (laser.transform.localPosition.x / -7) * (GlobalValues.projectileSpeed / 18f);
                laser.transform.localScale = new Vector3((laser.transform.localPosition.x / -7), 2, 1);
            }
            else
            {
                scaleFactor = 0;
            }
            start = laser.transform.localPosition;
            going = true;
            doIt2 = false;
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
            if (Mathf.Abs(scale.x) < 1 || Mathf.Abs(scale.y) < 1)
            {
                laser.transform.localScale = new Vector3(1, 1, 1);
                x = false;
                y = false;
                laser1.transform.parent = field.transform;
                laser1.transform.position = new Vector2(100, 100);
                laser1.transform.localScale = new Vector3(1, 1, 1);
                laser2.transform.parent = field.transform;
                laser2.transform.position = new Vector2(100, 100);
                laser2.transform.localScale = new Vector3(1, 1, 1);
                going = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
