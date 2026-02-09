using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiBouncingBall : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    GameObject circle, circle1, circle2, circle3;
    GameObject[] circles = new GameObject[4];
    Rigidbody2D[] circleRB = new Rigidbody2D[4];
    Vector2[] defaultVelocity = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    int[]bounces = { 0, 0, 0, 0 };
    bool notDone = false;
    bool[]passed = { false, false, false, false };
    bool[] dones = { false, false, false, false };
    // Start is called before the first frame update
    void Start()
    {
        circle = GameObject.Find("Circle");
        circle1 = GameObject.Find("Circle1");
        circle2 = GameObject.Find("Circle2");
        circle3 = GameObject.Find("Circle3");
        circles[0] = circle;
        circles[1] = circle1;
        circles[2] = circle2;
        circles[3] = circle3;
        for (int i = 0; i < circles.Length; i++)
        {
            circleRB[i] = circles[i].GetComponent<Rigidbody2D>();
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (doIt)
        {
            if (timer <= 0)
            {
                foreach (GameObject telegraph in MissionOperator.telegraphs)
                {
                    telegraph.SetActive(true);
                }
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                foreach (GameObject telegraph in MissionOperator.telegraphs)
                {
                    telegraph.SetActive(false);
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
            for(int i=0; i<circles.Length; i++)
            {
                bounces[i] = 0;
                circles[i].transform.localScale = new Vector3(2, 2, 1);
                if (i == 0)
                {
                    circles[i].transform.localPosition = new Vector3(0, 6);
                    circleRB[i].velocity = new Vector2(Random.Range(-2.0f, 2.0f), -GlobalValues.projectileSpeed * 2);
                }
                else if (i == 1)
                {
                    circles[i].transform.localPosition = new Vector3(0, -6);
                    circleRB[i].velocity = new Vector2(Random.Range(-2.0f, 2.0f), GlobalValues.projectileSpeed * 2);

                }
                else if (i == 2)
                {
                    circles[i].transform.localPosition = new Vector3(7, 0);
                    circleRB[i].velocity = new Vector2(-GlobalValues.projectileSpeed * 2, Random.Range(-2.0f, 2.0f));

                }
                else
                {
                    circles[i].transform.localPosition = new Vector3(-7, 0);
                    circleRB[i].velocity = new Vector2(GlobalValues.projectileSpeed * 2, Random.Range(-2.0f, 2.0f));

                }
                defaultVelocity[i] = circleRB[i].velocity;
            }
            doIt2 = false;
            notDone = true;
        }
        else if (notDone)
        {
            for(int i=0; i<circles.Length; i++)
            {
                if (i < 2)
                {
                    Vector2 veloc = circleRB[i].velocity;
                    veloc.x = defaultVelocity[i].x * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity[i].y);
                    veloc.y = defaultVelocity[i].y == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity[i].y / Mathf.Abs(defaultVelocity[i].y);
                    circleRB[i].velocity = veloc;
                }
                else
                {
                    Vector2 veloc = circleRB[i].velocity;
                    veloc.y = defaultVelocity[i].y * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity[i].x);
                    veloc.x = defaultVelocity[i].x == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity[i].x / Mathf.Abs(defaultVelocity[i].x);
                    circleRB[i].velocity = veloc;
                }
                Vector2 position = circles[i].transform.localPosition;
                if (!(Mathf.Abs(position.x) > 5 || Mathf.Abs(position.y) > 4))
                {
                    passed[i] = true;
                }
                if (bounces[i] < 5 && passed[i])
                {
                    if (Mathf.Abs(position.x) > 5 || Mathf.Abs(position.y) > 4)
                    {
                        Vector2 vel = circleRB[i].velocity;
                        vel.x = -vel.x + Random.Range(-vel.x / 4f, vel.x / 4f);
                        vel.y = -vel.y + Random.Range(-vel.y / 4f, vel.y / 4f);
                        circleRB[i].velocity = vel;

                        if (position.x > 5)
                        {
                            position.x = 5;
                            circles[i].transform.localPosition = position;
                        }
                        else if (position.x < -5)
                        {
                            position.x = -5;
                            circles[i].transform.localPosition = position;
                        }
                        if (position.y > 4)
                        {
                            position.y = 4;
                            circles[i].transform.localPosition = position;
                        }
                        else if (position.y < -4)
                        {
                            position.y = -4;
                            circles[i].transform.localPosition = position;
                        }
                        defaultVelocity[i] = circleRB[i].velocity;
                        bounces[i]++;
                    }
                }
                if (Mathf.Abs(position.x) > 8 || Mathf.Abs(position.y) > 7)
                {
                    passed[i] = false;
                    circleRB[i].velocity = new Vector2(0, 0);
                    circles[i].transform.localScale = new Vector2(1, 1);
                    dones[i] = true;
                }
            }

            notDone = false;
            foreach(bool done in dones)
            {
                if (!done)
                {
                    notDone = true;
                }
            }

            if (!notDone)
            {
                for(int i=0; i<dones.Length; i++)
                {
                    dones[i] = false;
                }
                MissionOperator.noPattern = true;
            }
        }
    }
}
