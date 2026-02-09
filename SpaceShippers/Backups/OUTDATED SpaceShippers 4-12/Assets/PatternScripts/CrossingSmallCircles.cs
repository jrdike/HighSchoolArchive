using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossingSmallCircles : MonoBehaviour
{
    public static bool doIt = false;
    static bool doIt2 = false;
    int x = 0;
    double timer = 0;
    GameObject[] circles = new GameObject[22];
    Vector2 zeroPosition = new Vector2(0, 0);
    Vector2 onePosition = new Vector2(0, 0);
    int zeroX = 0;
    int zeroY = 0;
    int oneX = 0;
    int oneY = 0;
    GameObject field;
    bool moving = false;
    // Start is called before the first frame update
    void Start()
    {
        field = GameObject.Find("ProjectileField");
        for(int i=0; i<circles.Length; i++)
        {
            if (i == 0)
            {
                circles[i] = GameObject.Find("Circle");
            }
            else
            {
                circles[i] = GameObject.Find("Circle" + i);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (doIt)
        {
            if (timer <= 0)
            {
                x = Random.Range(0, 4);
                if (x == 2)
                {
                    MissionOperator.telegraphs[3].SetActive(true);
                }
                else if (x == 3)
                {
                    MissionOperator.telegraphs[2].SetActive(true);
                }
                else
                {
                    MissionOperator.telegraphs[x].SetActive(true);
                }
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                if(x == 2)
                {
                    MissionOperator.telegraphs[3].SetActive(false);
                }
                else if(x == 3)
                {
                    MissionOperator.telegraphs[2].SetActive(false);
                }
                else
                {
                    MissionOperator.telegraphs[x].SetActive(false);
                }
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
            if (x == 0)
            {
                zeroX = 1;
                zeroY = 1;
                oneX = -1;
                oneY = 1;
            }
            else if (x == 1)
            {
                zeroX = -1;
                zeroY = -1;
                oneX = 1;
                oneY = -1;
            }
            else if (x == 2)
            {
                zeroX = -1;
                zeroY = 1;
                oneX = -1;
                oneY = -1;
            }
            else
            {
                zeroX = 1;
                zeroY = -1;
                oneX = 1;
                oneY = 1;
            }
            circles[0].transform.localScale = new Vector2(1, 1);
            circles[1].transform.localScale = new Vector2(1, 1);
            circles[0].transform.localPosition = new Vector2(6.6f * zeroX, 5.4f * zeroY);
            circles[1].transform.localPosition = new Vector2(6.6f * oneX, 5.4f * oneY);
            zeroPosition = new Vector2(-zeroX * 19.8f, -zeroY * 16.2f);
            onePosition = new Vector2(-oneX * 19.8f, -oneY * 16.2f);
            for (int i=2; i<circles.Length; i = i + 2)
            {
                circles[i].transform.localScale = new Vector2(1, 1);
                circles[i].transform.parent = circles[i - 2].transform;
                circles[i].transform.localPosition = new Vector2(1.1f * zeroX, 0.9f * zeroY);
            }
            for(int i=3; i<circles.Length; i = i + 2)
            {
                circles[i].transform.localScale = new Vector2(1, 1);
                circles[i].transform.parent = circles[i - 2].transform;
                circles[i].transform.localPosition = new Vector2(1.1f * oneX, 0.9f * oneY);
            }
            moving = true;
            doIt2 = false;
        }
        else
        {
            if (moving)
            {
                circles[0].transform.localPosition = Vector3.MoveTowards(circles[0].transform.localPosition, zeroPosition, GlobalValues.projectileSpeed * 0.05f);
                circles[1].transform.localPosition = Vector3.MoveTowards(circles[1].transform.localPosition, onePosition, GlobalValues.projectileSpeed * 0.05f);
            }
            if(Vector3.Distance(circles[0].transform.localPosition, zeroPosition) < 0.01 && Vector3.Distance(circles[1].transform.localPosition, onePosition) < 0.01)
            {
                circles[0].transform.localPosition = new Vector2(100, 100);
                circles[1].transform.localPosition = new Vector2(100, 100);
                for(int i=2; i<circles.Length; i++)
                {
                    circles[i].transform.parent = field.transform;
                }
                moving = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
