using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleWaveMediumCircles : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    GameObject[] circles = new GameObject[6];
    GameObject[] circles2 = new GameObject[6];
    Rigidbody2D circleRB;
    GameObject field;
    float xFactor = 0;
    float yFactor = 0;
    bool moving = false;
    Vector2 defaultVelocity = new Vector2(0, 0);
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
        for (int i = 0; i < circles.Length; i++)
        {
            circles2[i] = GameObject.Find("Circle" + (i + circles.Length));
        }
        circleRB = circles[0].GetComponent<Rigidbody2D>();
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
            circles[0].transform.localScale = new Vector2(2, 2);
            if (r == 0)
            {
                circles[0].transform.localPosition = new Vector3(-3, 6);
                circleRB.velocity = new Vector2(0, -GlobalValues.projectileSpeed * 2);
                xFactor = 0;
                yFactor = 1;
            }
            else if (r == 1)
            {
                circles[0].transform.localPosition = new Vector3(3, -6);
                circleRB.velocity = new Vector2(0, GlobalValues.projectileSpeed * 2);
                xFactor = 0;
                yFactor = -1;

            }
            else if (r == 2)
            {
                circles[0].transform.localPosition = new Vector3(7, -3);
                circleRB.velocity = new Vector2(-GlobalValues.projectileSpeed * 2, 0);
                xFactor = 1;
                yFactor = 0;
            }
            else
            {
                circles[0].transform.localPosition = new Vector3(-7, 3);
                circleRB.velocity = new Vector2(GlobalValues.projectileSpeed * 2, 0);
                xFactor = -1;
                yFactor = 0;
            }
            circles2[0].transform.parent = circles[0].transform;
            circles2[0].transform.localPosition = new Vector2(3 * yFactor, 3 * xFactor);
            circles2[0].transform.localScale = new Vector2(1, 1);
            for (int i = 1; i < circles.Length; i++)
            {
                circles[i].transform.parent = circles[0].transform;
                circles[i].transform.localScale = new Vector2(1, 1);
                float randX = xFactor == 0 ? i % 2 == 0 ? 0.2f : -0.2f : 0;
                float randY = yFactor == 0 ? i % 2 == 0 ? 0.2f : -0.2f : 0;
                circles[i].transform.localPosition = new Vector2(1.5f * xFactor * i + randX, 1.5f * yFactor * i + randY);
            }
            for (int i = 1; i < circles2.Length; i++)
            {
                circles2[i].transform.parent = circles2[0].transform;
                circles2[i].transform.localScale = new Vector2(1, 1);
                float randX = xFactor == 0 ? i % 2 == 0 ? 0.2f : -0.2f : 0;
                float randY = yFactor == 0 ? i % 2 == 0 ? 0.2f : -0.2f : 0;
                circles2[i].transform.localPosition = new Vector2(1.5f * xFactor * i + randX, 1.5f * yFactor * i + randY);
            }
            defaultVelocity = circleRB.velocity;
            doIt2 = false;
            moving = true;
        }
        else if (moving)
        {
            Vector2 veloc = circleRB.velocity;
            veloc.x = defaultVelocity.x == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.x / Mathf.Abs(defaultVelocity.x);
            veloc.y = defaultVelocity.y == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.y / Mathf.Abs(defaultVelocity.y);
            circleRB.velocity = veloc;
            Vector2 position = circles[0].transform.localPosition;
            if (Mathf.Abs(position.x) > 25 || Mathf.Abs(position.y) > 24)
            {
                circleRB.velocity = new Vector2(0, 0);
                foreach (GameObject circle in circles)
                {
                    circle.transform.parent = field.transform;
                    circle.transform.localScale = new Vector2(1, 1);
                }
                foreach (GameObject circle in circles2)
                {
                    circle.transform.parent = field.transform;
                    circle.transform.localScale = new Vector2(1, 1);
                }
                moving = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
