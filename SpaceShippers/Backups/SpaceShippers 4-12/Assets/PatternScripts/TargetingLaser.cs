using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    Vector2 startPoint = new Vector2(0, 0);
    Vector2 Point = new Vector2(0, 0);
    Vector2 endPoint = new Vector2(0, 0);
    GameObject laser, player;
    Quaternion defaultRotation;
    static float scaleFactor = 0;
    static float angle = 0;
    static int r = 0;
    float scaleFactorConstant = 1;
    bool going = false;
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaser0");
        defaultRotation = new Quaternion(0,0,0,0);
        player = GameObject.Find("Player");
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
            if (r == 0)
            {
                Point = new Vector2(Random.Range(-6.9f, 6.9f), 6);
            }
            else if (r == 1)
            {
                Point = new Vector2(Random.Range(-6.9f, 6.9f), -6);
                laser.transform.Rotate(Vector3.forward * 180);
            }
            else if (r == 2)
            {
                Point = new Vector2(7, Random.Range(-5.9f, 5.9f));
                laser.transform.Rotate(Vector3.back * 90);
            }
            else
            {
                Point = new Vector2(-7, Random.Range(-5.9f, 5.9f));
                laser.transform.Rotate(Vector3.forward * 90);
            }
            laser.transform.localPosition = Point;
            laser.transform.localScale = new Vector3(1, 1, 1);
            scaleFactor = (GlobalValues.projectileSpeed / 18f);
            startPoint = laser.transform.position;
            endPoint = player.transform.position;
            float adjacent = 0;
            float opposite = 0;
            if (r == 0)
            {
                adjacent = startPoint.y - endPoint.y;
                opposite = endPoint.x - startPoint.x;
            }
            else if (r == 1)
            {
                adjacent = endPoint.y - startPoint.y;
                opposite = startPoint.x - endPoint.x;
            }
            else if (r == 2)
            {
                adjacent = startPoint.x - endPoint.x;
                opposite = startPoint.y - endPoint.y;
            }
            else
            {
                adjacent = endPoint.x - startPoint.x;
                opposite = endPoint.y - startPoint.y;
            }
            angle = Mathf.Atan2(opposite, adjacent);
            angle = angle * 180 / Mathf.PI;
            laser.transform.Rotate(Vector3.forward * angle);
            doIt2 = false;
            going = true;
        }
        else if(going)
        {
            scaleFactor = (GlobalValues.projectileSpeed / 18f) * scaleFactorConstant;
            Vector2 scale = laser.transform.localScale;
            scale.y = scale.y + scaleFactor;
            if (Mathf.Abs(scale.y) > 18)
            {
                Vector2 pos = laser.transform.localPosition;
                laser.transform.localPosition = pos;
                float tempAngle = angle * Mathf.PI / 180;
                if(r == 0)
                {
                    pos.y = pos.y - 18 * Mathf.Cos(tempAngle);
                    pos.x = pos.x + 18 * Mathf.Sin(tempAngle);
                }
                else if(r == 1)
                {
                    pos.y = pos.y + 18 * Mathf.Cos(tempAngle);
                    pos.x = pos.x - 18 * Mathf.Sin(tempAngle);
                }
                else if(r == 2)
                {
                    pos.x = pos.x - 18 * Mathf.Cos(tempAngle);
                    pos.y = pos.y - 18 * Mathf.Sin(tempAngle);
                }
                else
                {

                    pos.x = pos.x + 18 * Mathf.Cos(tempAngle);
                    pos.y = pos.y + 18 * Mathf.Sin(tempAngle);
                }
                laser.transform.Rotate(Vector3.forward * 180);
                laser.transform.localPosition = pos;
                scaleFactor = -scaleFactor;
                scaleFactorConstant = -1;
            }
            laser.transform.localScale = scale;
            if (Mathf.Abs(scale.y) < 1)
            {
                scaleFactorConstant = 1;
                laser.transform.localScale = new Vector3(1, 1, 1);
                going = false;
                scaleFactor = 0;
                laser.transform.rotation = defaultRotation;
                MissionOperator.noPattern = true;
            }
        }
    }
}
