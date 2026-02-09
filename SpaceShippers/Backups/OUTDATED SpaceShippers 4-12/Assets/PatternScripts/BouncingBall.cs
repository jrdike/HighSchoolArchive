using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncingBall : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int x = 0;
    double timer = 0;
    GameObject circle;
    Rigidbody2D circleRB;
    int bounces = 0;
    bool notDone = false;
    bool passed = false;
    Vector2 defaultVelocity = new Vector2(0, 0);
    // Start is called before the first frame update
    void Start()
    {
        circle = GameObject.Find("Circle");
        circleRB = circle.GetComponent<Rigidbody2D>();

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
            bounces = 0;
            circle.transform.localScale = new Vector3(2, 2, 1);
            if (x == 0)
            {
                circle.transform.localPosition = new Vector3(0, 6);
                circleRB.velocity = new Vector2(Random.Range(-2.0f, 2.0f), -GlobalValues.projectileSpeed * 2);
            }
            else if (x == 1)
            {
                circle.transform.localPosition = new Vector3(0, -6);
                circleRB.velocity = new Vector2(Random.Range(-2.0f, 2.0f), GlobalValues.projectileSpeed * 2);

            }
            else if (x == 2)
            {
                circle.transform.localPosition = new Vector3(7, 0);
                circleRB.velocity = new Vector2(-GlobalValues.projectileSpeed * 2, Random.Range(-2.0f, 2.0f));

            }
            else
            {
                circle.transform.localPosition = new Vector3(-7, 0);
                circleRB.velocity = new Vector2(GlobalValues.projectileSpeed * 2, Random.Range(-2.0f, 2.0f));

            }
            defaultVelocity = circleRB.velocity;
            doIt2 = false;
            notDone = true;
        }
        else if(notDone)
        {
            if (x < 2)
            {
                Vector2 veloc = circleRB.velocity;
                veloc.x = defaultVelocity.x * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity.y);
                veloc.y = defaultVelocity.y == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.y / Mathf.Abs(defaultVelocity.y);
                circleRB.velocity = veloc;
            }
            else
            {
                Vector2 veloc = circleRB.velocity;
                veloc.y = defaultVelocity.y * GlobalValues.projectileSpeed / Mathf.Abs(defaultVelocity.x);
                veloc.x = defaultVelocity.x == 0 ? 0 : 2 * GlobalValues.projectileSpeed * defaultVelocity.x / Mathf.Abs(defaultVelocity.x);
                circleRB.velocity = veloc;
            }
            Vector2 position = circle.transform.localPosition;
            if(!(Mathf.Abs(position.x) > 5 || Mathf.Abs(position.y) > 4))
            {
                passed = true;
            }
            if (bounces < 5 && passed)
            {
                if (Mathf.Abs(position.x) > 5 || Mathf.Abs(position.y) > 4)
                {
                    Vector2 vel = circleRB.velocity;
                    vel.x = -vel.x + Random.Range(-vel.x / 4f, vel.x / 4f);
                    vel.y = -vel.y + Random.Range(-vel.y / 4f, vel.y / 4f);
                    circleRB.velocity = vel;

                    if(position.x > 5)
                    {
                        position.x = 5;
                        circle.transform.localPosition = position;
                    }
                    else if(position.x < -5)
                    {
                        position.x = -5;
                        circle.transform.localPosition = position;
                    }
                    if(position.y > 4)
                    {
                        position.y = 4;
                        circle.transform.localPosition = position;
                    }
                    else if(position.y < -4)
                    {
                        position.y = -4;
                        circle.transform.localPosition = position;
                    }
                    defaultVelocity = circleRB.velocity;
                    bounces++;
                }
            }
            if (Mathf.Abs(position.x) > 8 || Mathf.Abs(position.y) > 7)
            {
                passed = false;
                circle.transform.localScale = new Vector2(1, 1);
                circleRB.velocity = new Vector2(0, 0);
                notDone = false;
                MissionOperator.noPattern = true;
            }
        }
    }
}
