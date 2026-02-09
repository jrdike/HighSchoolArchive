using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiTargetingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    Vector2[] startPoint = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    Vector2[] Point = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    Vector2 endPoint = new Vector2(0, 0);
    GameObject laser, laser1, laser2, laser3, laser4, laser5, player;
    GameObject[] lasers = new GameObject[6];
    Quaternion defaultRotation;
    static float[]scaleFactor = { 0, 0, 0, 0, 0, 0 };
    static float[] scaleFactorConstant = { 1, 1, 1, 1, 1, 1 };
    static float[] angle = { 0, 0, 0, 0, 0, 0 };
    static int[] r = { 0, 0, 0, 0, 0, 0 };
    static bool[] made = { false, false, false, false, false, false };
    static bool[] dones = { false, false, false, false, false, false };
    float t = 0;
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaser5");
        laser1 = GameObject.Find("TopLaser6");
        laser2 = GameObject.Find("TopLaser7");
        laser3 = GameObject.Find("TopLaser3");
        laser4 = GameObject.Find("TopLaser4");
        laser5 = GameObject.Find("TopLaser8");
        lasers[0] = laser;
        lasers[1] = laser1;
        lasers[2] = laser2;
        lasers[3] = laser3;
        lasers[4] = laser4;
        lasers[5] = laser5;
        defaultRotation = new Quaternion(0, 0, 0, 0);
        laser.transform.rotation = defaultRotation;
        player = GameObject.Find("Player");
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
            float ti = 180f/GlobalValues.projectileSpeed;
            t++;
            endPoint = player.transform.position;
            for (int i = 0; i < lasers.Length; i++)
            {
                if (!made[i] && t > (i * ti))
                {
                    scaleFactor[i] = (GlobalValues.projectileSpeed / 18f);
                    r[i] = Random.Range(0, 4);
                    if (r[i] == 0)
                    {
                        Point[i] = new Vector2(Random.Range(-6.9f, 6.9f), 6);
                    }
                    else if (r[i] == 1)
                    {
                        Point[i] = new Vector2(Random.Range(-6.9f, 6.9f), -6);
                        lasers[i].transform.Rotate(Vector3.forward * 180);
                    }
                    else if (r[i] == 2)
                    {
                        Point[i] = new Vector2(7, Random.Range(-5.9f, 5.9f));
                        lasers[i].transform.Rotate(Vector3.back * 90);
                    }
                    else
                    {
                        Point[i] = new Vector2(-7, Random.Range(-5.9f, 5.9f));
                        lasers[i].transform.Rotate(Vector3.forward * 90);
                    }
                    lasers[i].transform.localPosition = Point[i];
                    lasers[i].transform.localScale = new Vector3(1, 1, 1);
                    startPoint[i] = lasers[i].transform.position;
                    float adjacent = 0;
                    float opposite = 0;
                    if (r[i] == 0)
                    {
                        adjacent = startPoint[i].y - endPoint.y;
                        opposite = endPoint.x - startPoint[i].x;
                    }
                    else if (r[i] == 1)
                    {
                        adjacent = endPoint.y - startPoint[i].y;
                        opposite = startPoint[i].x - endPoint.x;
                    }
                    else if (r[i] == 2)
                    {
                        adjacent = startPoint[i].x - endPoint.x;
                        opposite = startPoint[i].y - endPoint.y;
                    }
                    else
                    {
                        adjacent = endPoint.x - startPoint[i].x;
                        opposite = endPoint.y - startPoint[i].y;
                    }
                    angle[i] = Mathf.Atan2(opposite, adjacent);
                    angle[i] = angle[i] * 180 / Mathf.PI;
                    lasers[i].transform.Rotate(Vector3.forward * angle[i]);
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
                t = 0;
                doIt2 = false;
            }
        }
        for (int i = 0; i < lasers.Length; i++)
        {
            if (made[i])
            {
                scaleFactor[i] = (GlobalValues.projectileSpeed / 18f) * scaleFactorConstant[i];
                Vector2 scale = lasers[i].transform.localScale;
                scale.y = scale.y + scaleFactor[i];
                lasers[i].transform.localScale = scale;
            }
        }
        for (int i = 0; i < lasers.Length; i++)
        {
            Vector2 scale = lasers[i].transform.localScale;
            if (Mathf.Abs(scale.y) > 18)
            {
                Vector2 pos = lasers[i].transform.localPosition;
                lasers[i].transform.localPosition = pos;
                float tempAngle = angle[i] * Mathf.PI / 180;
                if (r[i] == 0)
                {
                    pos.y = pos.y - 18 * Mathf.Cos(tempAngle);
                    pos.x = pos.x + 18 * Mathf.Sin(tempAngle);
                }
                else if (r[i] == 1)
                {
                    pos.y = pos.y + 18 * Mathf.Cos(tempAngle);
                    pos.x = pos.x - 18 * Mathf.Sin(tempAngle);
                }
                else if (r[i] == 2)
                {
                    pos.x = pos.x - 18 * Mathf.Cos(tempAngle);
                    pos.y = pos.y - 18 * Mathf.Sin(tempAngle);
                }
                else
                {

                    pos.x = pos.x + 18 * Mathf.Cos(tempAngle);
                    pos.y = pos.y + 18 * Mathf.Sin(tempAngle);
                }
                lasers[i].transform.Rotate(Vector3.forward * 180);
                lasers[i].transform.localPosition = pos;
                scaleFactor[i] = -scaleFactor[i];
                scaleFactorConstant[i] = -1;
            }

            if (Mathf.Abs(scale.y) < 1)
            {
                lasers[i].transform.localScale = new Vector3(1, 1, 1);
                scaleFactor[i] = 0;
                scaleFactorConstant[i] = 1;
                lasers[i].transform.rotation = defaultRotation;
                made[i] = false;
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
            laser.transform.rotation = defaultRotation;
            for (int i = 0; i < dones.Length; i++)
            {
                dones[i] = false;
                t = 0;
            }
            MissionOperator.noPattern = true;
        }
    }
}
