using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleMediumCircle : MonoBehaviour
{
    public static bool doIt = false;
    static bool doIt2 = false;
    static int z = 0;
    double timer = 0;
    int r = 0;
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
            circle1.transform.parent = circle.transform;
            circle.transform.localScale = new Vector3(2, 2, 1);
            circle1.transform.localScale = new Vector3(1, 1, 1);
            if (r == 0)
            {
                circle.transform.localPosition = new Vector3(3, 6);
                circle1.transform.localPosition = new Vector3(-3, 0);
                circleRB.velocity = new Vector2(Random.Range(-1.0f, 1.0f), -GlobalValues.projectileSpeed * 2);
                z = -7;
            }
            else if (r == 1)
            {
                circle.transform.localPosition = new Vector3(3, -6);
                circle1.transform.localPosition = new Vector3(-3, 0);
                circleRB.velocity = new Vector2(Random.Range(-1.0f, 1.0f), GlobalValues.projectileSpeed * 2);
                z = 7;

            }
            else if (r == 2)
            {
                circle.transform.localPosition = new Vector3(7, 3);
                circle1.transform.localPosition = new Vector3(0, -3);
                circleRB.velocity = new Vector2(-GlobalValues.projectileSpeed * 2, Random.Range(-1.0f, 1.0f));
                z = -8;

            }
            else
            {
                circle.transform.localPosition = new Vector3(-7, 3);
                circle1.transform.localPosition = new Vector3(0, -3);
                circleRB.velocity = new Vector2(GlobalValues.projectileSpeed * 2, Random.Range(-1.0f, 1.0f));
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
                veloc.y = defaultVelocity.y == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.y / Mathf.Abs(defaultVelocity.y);
                circleRB.velocity = veloc;
            }
            else if (Mathf.Abs(z) == 8)
            {
                Vector2 veloc = circleRB.velocity;
                veloc.y = defaultVelocity.y * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity.x);
                veloc.x = defaultVelocity.x == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.x / Mathf.Abs(defaultVelocity.x);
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
                    MissionOperator.noPattern = true;
                }
            }
        }
    }
}
