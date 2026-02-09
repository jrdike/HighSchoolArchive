using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    GameObject boomerang, player;
    Vector2 startPoint = new Vector2(0, 0);
    Vector2 endPoint = new Vector2(0, 0);
    int r = 0;
    int s = 0;
    int b = 0;
    int xFactor = 1;
    int yFactor = 1;
    static bool forward = false;
    static bool arcing = false;
    static bool returning = false;
    float arctime = 0;
    float relX = 0;
    float relY = 0;
    float angle = 0;
    Quaternion defaultRotation = new Quaternion(0, 0, 0, 0);
    // Start is called before the first frame update
    void Start()
    {
        boomerang = GameObject.Find("Boomerang");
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
            boomerang.transform.localRotation = defaultRotation;
            boomerang.transform.localScale = new Vector3(2, 2, 1);
            s = Random.Range(-1, 2);
            bool notzero = true;
            while (notzero)
            {
                s = s != Mathf.Abs(1) ? Random.Range(-1, 2) : s;
                notzero = s != Mathf.Abs(1) ? true : false;
            }
            if (r == 0)
            {
                startPoint = new Vector2(Random.Range(-6.9f, 6.9f), 7);
                endPoint = new Vector2(s * 3, -2);
                xFactor = 3;
                yFactor = 2;
                b = -1;
            }
            else if (r == 1)
            {
                startPoint = new Vector2(Random.Range(-6.9f, 6.9f), -7);
                endPoint = new Vector2(s * 3, 2);
                xFactor = 3;
                yFactor = 2;
                b = 1;
            }
            else if (r == 2)
            {
                startPoint = new Vector2(8, Random.Range(-5.9f, 5.9f));
                endPoint = new Vector2(-3, s * 3);
                xFactor = 2;
                yFactor = 3;
                b = 1;
            }
            else
            {
                startPoint = new Vector2(-8, Random.Range(-5.9f, 5.9f));
                endPoint = new Vector2(3, s * 3);
                xFactor = 2;
                yFactor = 3;
                b = -1;
            }
            boomerang.transform.localPosition = startPoint;
            doIt2 = false;
            forward = true;
        }
        else if (forward)
        {
            boomerang.transform.localPosition = Vector3.MoveTowards(boomerang.transform.localPosition, endPoint, GlobalValues.projectileSpeed / 18f);
            boomerang.transform.Rotate(Vector3.forward * GlobalValues.projectileSpeed);
            if (Vector3.Distance(boomerang.transform.localPosition, endPoint) < 0.001 && returning)
            {
                boomerang.transform.localPosition = endPoint;
                forward = false;
                returning = false;
                MissionOperator.noPattern = true;
            }
            else if (Vector3.Distance(boomerang.transform.localPosition, endPoint) < 0.001)
            {
                boomerang.transform.localPosition = endPoint;
                forward = false;
                arcing = true;
                float miniAngle = -b * s * Mathf.PI * 0.5f;
                if (r == 0)
                {
                    relX = 0;
                    relY = -2;
                    angle = Mathf.PI * -0.5f + miniAngle;
                }
                else if (r == 1)
                {
                    relX = 0;
                    relY = 2;
                    angle = Mathf.PI * 0.5f + miniAngle;
                }
                else if (r == 2)
                {
                    relX = -3;
                    relY = 0;
                    angle = Mathf.PI + miniAngle;
                }
                else
                {
                    relX = 3;
                    relY = 0;
                    angle = 0 + miniAngle;
                }
            }
        }
        else if (arcing)
        {
            boomerang.transform.Rotate(Vector3.forward * 2 * GlobalValues.projectileSpeed);
            if(MissionOperator.m != null)
            {
                arctime = arctime + MissionOperator.m.getDifficulty() * Mathf.PI / 54;
                angle = angle + MissionOperator.m.getDifficulty() * Mathf.PI / 54 * b * s;
            }

            float x = relX + Mathf.Cos(angle) * xFactor;
            float y = relY + Mathf.Sin(angle) * yFactor;
            boomerang.transform.localPosition = new Vector2(x, y);
            
            if(arctime > Mathf.PI)
            {
                arctime = 0;
                arcing = false;
                forward = true;
                returning = true;
                endPoint = startPoint;
                startPoint = boomerang.transform.localPosition;
            }
        }
    }
}
