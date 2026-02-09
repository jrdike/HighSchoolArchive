using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMediumCircles : MonoBehaviour
{
    public static bool doIt = false;
    double timer = 0;
    static bool doIt2 = false;
    static bool going = false;
    GameObject[] circles = new GameObject[12];
    Rigidbody2D[] circleRBs = new Rigidbody2D[12];
    static bool[] made = new bool[12];
    static bool[] dones = new bool[12];
    Vector2[] defaultVelocity = new Vector2[12];
    float t = 0;
    int r = 0;
    // Start is called before the first frame update
    void Start()
    {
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
            circleRBs[i] = circles[i].GetComponent<Rigidbody2D>();
            made[i] = false;
            dones[i] = false;
            defaultVelocity[i] = new Vector2(0, 0);
        }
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
            float ti = GlobalValues.projectileSpeed == 0 ? 2000000 : 90f / GlobalValues.projectileSpeed;
            t = t + MissionOperator.timeConstant;
            for (int i = 0; i < circles.Length; i++)
            {
                if (!made[i] && t > (i * ti))
                {
                    circles[i].transform.localScale = new Vector2(2, 2);
                    if (r == 0)
                    {
                        circles[i].transform.localPosition = new Vector2(Random.Range(-4.9f, 4.9f), 8);
                        circleRBs[i].velocity = new Vector2(Random.Range(-2.0f, 2.0f), -GlobalValues.projectileSpeed);
                    }
                    else if (r == 1)
                    {
                        circles[i].transform.localPosition = new Vector2(Random.Range(-4.9f, 4.9f), -8);
                        circleRBs[i].velocity = new Vector2(Random.Range(-2.0f, 2.0f), GlobalValues.projectileSpeed);
                    }
                    else if (r == 2)
                    {
                        circles[i].transform.localPosition = new Vector2(9, Random.Range(-3.9f, 3.9f));
                        circleRBs[i].velocity = new Vector2(-GlobalValues.projectileSpeed, Random.Range(-2.0f, 2.0f));
                    }
                    else
                    {
                        circles[i].transform.localPosition = new Vector2(-9, Random.Range(-3.9f, 3.9f));
                        circleRBs[i].velocity = new Vector2(GlobalValues.projectileSpeed, Random.Range(-2.0f, 2.0f));
                    }
                    defaultVelocity[i] = circleRBs[i].velocity;
                    made[i] = true;
                }
            }
            bool allMade = true;
            foreach (bool madeIt in made)
            {
                if (!madeIt)
                {
                    allMade = false;
                }
            }
            if (allMade)
            {
                doIt2 = false;
                going = true;
            }
        }
        else if (going)
        {
            for (int i = 0; i < circles.Length; i++)
            {
            
                Vector2 position = circles[i].transform.localPosition;
                if (Mathf.Abs(position.x) > 9 || Mathf.Abs(position.y) > 8)
                {
                    circleRBs[i].velocity = new Vector2(0, 0);
                    circles[i].transform.localScale = new Vector2(1, 1);
                    dones[i] = true;
                }
            }
            bool allDone = true;
            foreach (bool done in dones)
            {
                if (!done)
                {
                    allDone = false;
                }
            }
            if (allDone)
            {
                for (int i = 0; i < made.Length; i++)
                {
                    made[i] = false;
                    dones[i] = false;
                }
                t = 0;
                going = false;
                MissionOperator.noPattern = true;
            }
        }
        for(int i=0; i<made.Length; i++)
        {
            if (made[i])
            {
                if (r < 2)
                {
                    Vector2 veloc = circleRBs[i].velocity;
                    veloc.x = defaultVelocity[i].x * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity[i].y);
                    veloc.y = defaultVelocity[i].y == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].y / Mathf.Abs(defaultVelocity[i].y);
                    circleRBs[i].velocity = veloc;
                }
                else
                {
                    Vector2 veloc = circleRBs[i].velocity;
                    veloc.y = defaultVelocity[i].y * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity[i].x);
                    veloc.x = defaultVelocity[i].x == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].x / Mathf.Abs(defaultVelocity[i].x);
                    circleRBs[i].velocity = veloc;
                }
            }
        }
    }
}
