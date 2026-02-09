using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossingMediumCircles : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int x = 0;
    double timer = 0;
    GameObject[] circles = new GameObject[10];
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
        for (int i = 0; i < circles.Length; i++)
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
                if (x == 2)
                {
                    MissionOperator.telegraphs[3].SetActive(false);
                }
                else if (x == 3)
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
            circles[0].transform.localPosition = new Vector2(7.5f * zeroX, 6f * zeroY);
            circles[1].transform.localPosition = new Vector2(7.5f * oneX, 6f * oneY);
            zeroPosition = new Vector2(-zeroX * 22.5f, -zeroY * 18f);
            onePosition = new Vector2(-oneX * 22.5f, -oneY * 18f);
            circles[0].transform.localScale = new Vector2(2, 2);
            circles[1].transform.localScale = new Vector2(2, 2);
            for (int i = 2; i < circles.Length; i = i + 2)
            {
                circles[i].transform.parent = circles[i - 2].transform;
                circles[i].transform.localPosition = new Vector2(1.25f * zeroX, 1f * zeroY);
                circles[i].transform.localScale = new Vector2(1, 1);
            }
            for (int i = 3; i < circles.Length; i = i + 2)
            {
                circles[i].transform.parent = circles[i - 2].transform;
                circles[i].transform.localPosition = new Vector2(1.25f * oneX, 1f * oneY);
                circles[i].transform.localScale = new Vector2(1, 1);
            }
            moving = true;
            doIt2 = false;
        }
        else
        {
            if (moving)
            {
                circles[0].transform.localPosition = Vector3.MoveTowards(circles[0].transform.localPosition, zeroPosition, GlobalValues.projectileSpeed * 0.026f);
                circles[1].transform.localPosition = Vector3.MoveTowards(circles[1].transform.localPosition, onePosition, GlobalValues.projectileSpeed * 0.026f);
            }
            if (Vector3.Distance(circles[0].transform.localPosition, zeroPosition) < 0.001 && Vector3.Distance(circles[1].transform.localPosition, onePosition) < 0.001)
            {
                
                circles[0].transform.localPosition = new Vector2(100, 100);
                circles[0].transform.localScale = new Vector3(1, 1, 1);
                circles[1].transform.localPosition = new Vector2(100, 100);
                circles[1].transform.localScale = new Vector3(1, 1, 1);
                for (int i = 2; i < circles.Length; i++)
                {
                    circles[i].transform.parent = field.transform;
                    circles[i].transform.localScale = new Vector3(1, 1, 1);
                }
                moving = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
