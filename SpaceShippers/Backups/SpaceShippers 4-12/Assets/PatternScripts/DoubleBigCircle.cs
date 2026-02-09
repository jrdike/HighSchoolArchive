using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleBigCircle : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int x = 0;
    double timer = 0;
    static int z = 0;
    GameObject circle;
    Rigidbody2D circleRB;
    GameObject circle1;
    GameObject field;
    bool going = false;
    Vector2 defaultVelocity = new Vector2(0, 0);
    // Start is called before the first frame update
    void Start()
    {
        circle = GameObject.Find("Circle");
        circleRB = circle.GetComponent<Rigidbody2D>();
        circle1 = GameObject.Find("Circle1");
        field = GameObject.Find("ProjectileField");
    }

    // Update is called once per frame
    void Update()
    {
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
            circle1.transform.parent = circle.transform;
            circle.transform.localScale = new Vector3(4, 4, 1);
            circle1.transform.localScale = new Vector3(1, 1, 1);
            if (x == 0)
            {
                circle.transform.localPosition = new Vector3(3, 7);
                circle1.transform.localPosition = new Vector3(-1.5f, 0);
                circleRB.velocity = new Vector2(Random.Range(-1.0f, 1.0f), -GlobalValues.projectileSpeed);
                z = -7;
            }
            else if (x == 1)
            {
                circle.transform.localPosition = new Vector3(3, -7);
                circle1.transform.localPosition = new Vector3(-1.5f, 0);
                circleRB.velocity = new Vector2(Random.Range(-1.0f, 1.0f), GlobalValues.projectileSpeed);
                z = 7;

            }
            else if (x == 2)
            {
                circle.transform.localPosition = new Vector3(8, 3);
                circle1.transform.localPosition = new Vector3(0, -1.5f);
                circleRB.velocity = new Vector2(-GlobalValues.projectileSpeed, Random.Range(-1.0f, 1.0f));
                z = -8;

            }
            else
            {
                circle.transform.localPosition = new Vector3(-8, 3);
                circle1.transform.localPosition = new Vector3(0, -1.5f);
                circleRB.velocity = new Vector2(GlobalValues.projectileSpeed, Random.Range(-1.0f, 1.0f));
                z = 8;

            }
            defaultVelocity = circleRB.velocity;
            going = true;
            doIt2 = false;
        }
        else if(going)
        {
            if (Mathf.Abs(z) == 7)
            {
                Vector2 veloc = circleRB.velocity;
                veloc.x = defaultVelocity.x * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity.y);
                veloc.y = defaultVelocity.y == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity.y / Mathf.Abs(defaultVelocity.y);
                circleRB.velocity = veloc;
            }
            else if (Mathf.Abs(z) == 8)
            {
                Vector2 veloc = circleRB.velocity;
                veloc.y = defaultVelocity.y * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity.x);
                veloc.x = defaultVelocity.x == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity.x / Mathf.Abs(defaultVelocity.x);
                circleRB.velocity = veloc;
            }
            if (z == 7)
            {
                if (circle.transform.localPosition.y > z)
                {
                    circleRB.velocity = new Vector2(0, 0);
                    circle.transform.localScale = new Vector3(1, 1, 1);
                    circle1.transform.parent = field.transform;
                    circle1.transform.position = new Vector2(100, 100);
                    z = -10000;
                    going = false;
                    MissionOperator.noPattern = true;
                }
            }
            else if (z == -7)
            {
                if (circle.transform.localPosition.y < z)
                {
                    circleRB.velocity = new Vector2(0, 0);
                    circle.transform.localScale = new Vector3(1, 1, 1);
                    circle1.transform.parent = field.transform;
                    circle1.transform.position = new Vector2(100, 100);
                    z = 10000;
                    going = false;
                    MissionOperator.noPattern = true;
                }
            }
            else if (z == 8)
            {
                if (circle.transform.localPosition.x > z)
                {
                    circleRB.velocity = new Vector2(0, 0);
                    circle.transform.localScale = new Vector3(1, 1, 1);
                    circle1.transform.parent = field.transform;
                    circle1.transform.position = new Vector2(100, 100);
                    z = -10000;
                    going = false;
                    MissionOperator.noPattern = true;
                }
            }
            else if (z == -8)
            {
                if (circle.transform.localPosition.x < z)
                {
                    circleRB.velocity = new Vector2(0, 0);
                    circle.transform.localScale = new Vector3(1, 1, 1);
                    circle1.transform.parent = field.transform;
                    circle1.transform.position = new Vector2(100, 100);
                    z = 10000;
                    going = false;
                    MissionOperator.noPattern = true;
                }
            }
        }
    }
}
