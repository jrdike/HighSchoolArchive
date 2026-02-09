using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterlockingWaveMediumCircles : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int x = 0;
    double timer = 0;
    GameObject[] circles = new GameObject[12];
    GameObject field;
    float speedConstant = 0;
    bool isX = false;
    bool isY = false;
    float xFactor = 0;
    float yFactor = 0;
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
        speedConstant = GlobalValues.projectileSpeed * 0.03f;
        if (doIt)
        {
            if (timer <= 0)
            {
                x = Random.Range(0, 4);
                MissionOperator.telegraphs[x].SetActive(true);
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                MissionOperator.telegraphs[x].SetActive(false);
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
                isY = true;
                isX = false;
                xFactor = 1;
                yFactor = -1;
                circles[0].transform.localPosition = new Vector2(-3, 7);
                circles[1].transform.localPosition = new Vector2(3, 7);
            }
            else if (x == 1)
            {
                isY = true;
                isX = false;
                xFactor = 1;
                yFactor = 1;
                circles[0].transform.localPosition = new Vector2(3, -7);
                circles[1].transform.localPosition = new Vector2(-3, -7);
            }
            else if (x == 2)
            {
                isX = true;
                isY = false;
                xFactor = -1;
                yFactor = 1;
                circles[0].transform.localPosition = new Vector2(8, 3);
                circles[1].transform.localPosition = new Vector2(8, -3);
            }
            else
            {
                isX = true;
                isY = false;
                xFactor = 1;
                yFactor = 1;
                circles[0].transform.localPosition = new Vector2(-8, -3);
                circles[1].transform.localPosition = new Vector2(-8, 3);
            }
            circles[0].transform.localScale = new Vector2(2, 2);
            circles[1].transform.localScale = new Vector2(2, 2);
            for (int i = 2; i < circles.Length; i = i + 2)
            {
                circles[i].transform.localScale = new Vector2(1, 1);
                circles[i].transform.parent = circles[i - 2].transform;
                float posX = isX ? -xFactor * 1.5f : 0;
                float posY = isY ? -yFactor * 1.5f : 0;
                circles[i].transform.localPosition = new Vector2(posX, posY);
                circles[i].transform.localScale = new Vector2(1, 1);
            }
            for (int i = 3; i < circles.Length; i = i + 2)
            {
                circles[i].transform.localScale = new Vector2(1, 1);
                circles[i].transform.parent = circles[i - 2].transform;
                float posX = isX ? -xFactor * 1.5f : 0;
                float posY = isY ? -yFactor * 1.5f : 0;
                circles[i].transform.localPosition = new Vector2(posX, posY);
                circles[i].transform.localScale = new Vector2(1, 1);
            }
            moving = true;
            doIt2 = false;
        }
        else
        {
            if (moving && isX && Mathf.Abs(circles[0].transform.localPosition.x) > 22 && Mathf.Abs(circles[1].transform.localPosition.x) > 22)
            {
                circles[0].transform.localPosition = new Vector2(100, 100);
                circles[1].transform.localPosition = new Vector2(100, 100);
                for (int i = 2; i < circles.Length; i++)
                {
                    circles[i].transform.parent = field.transform;
                    circles[i].transform.localScale = new Vector2(1, 1);
                }
                moving = false;
                MissionOperator.noPattern = true;
            }
            else if (moving && isY && Mathf.Abs(circles[0].transform.localPosition.y) > 21.5f && Mathf.Abs(circles[1].transform.localPosition.y) > 21.5f)
            {
                circles[0].transform.localPosition = new Vector2(100, 100);
                circles[1].transform.localPosition = new Vector2(100, 100);
                for (int i = 2; i < circles.Length; i++)
                {
                    circles[i].transform.parent = field.transform;
                    circles[i].transform.localScale = new Vector2(1, 1);
                }
                moving = false;
                MissionOperator.noPattern = true;
            }

            if (moving)
            {
                Vector2 zeroPosition = circles[0].transform.localPosition;
                Vector2 onePosition = circles[1].transform.localPosition;
                if (isX)
                {
                    zeroPosition.x = zeroPosition.x + xFactor * speedConstant;
                    circles[0].transform.localPosition = zeroPosition;
                    onePosition.x = onePosition.x + xFactor * speedConstant;
                    circles[1].transform.localPosition = onePosition;
                }
                else if (isY)
                {
                    zeroPosition.y = zeroPosition.y + yFactor * speedConstant;
                    circles[0].transform.localPosition = zeroPosition;
                    onePosition.y = onePosition.y + yFactor * speedConstant;
                    circles[1].transform.localPosition = onePosition;
                }
                for (int i = 0; i < circles.Length; i++)
                {
                    circles[i].transform.parent = field.transform;
                    Vector2 position = circles[i].transform.localPosition;
                    if (isX)
                    {
                        position.y = i % 2 == 0 ? 3 * Mathf.Sin(position.x * Mathf.PI / 12) : -3 * Mathf.Sin(position.x * Mathf.PI / 12);
                        circles[i].transform.localPosition = position;
                    }
                    else if (isY)
                    {
                        position.x = i % 2 == 0 ? 3 * Mathf.Sin(position.y * Mathf.PI / 10) : -3 * Mathf.Sin(position.y * Mathf.PI / 10);
                        circles[i].transform.localPosition = position;
                    }
                    if (i > 1)
                    {
                        circles[i].transform.parent = i % 2 == 0 ? circles[0].transform : circles[1].transform;
                    }
                }
            }

        }

    }
}
