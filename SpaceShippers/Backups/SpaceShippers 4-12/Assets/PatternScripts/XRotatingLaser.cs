using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRotatingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    GameObject laser, laser1;
    GameObject[] lasers = new GameObject[2];
    Quaternion defaultRotation = new Quaternion(0, 0, 0, 0);
    float scaleFactor = 0;
    static bool x = false;
    static bool x2 = false;
    static bool y = false;
    static bool y2 = false;
    static bool[] xs = { x, x2 };
    static bool[] ys = { y, y2 };
    bool moving = false;
    bool rotating = false;
    static float angle = 0;
    static float angle2 = 0;
    float[] angles = { angle, angle2 };
    float arctime = 0;
    float rotationConstant = 0;
    float scaleFactorConstant = 1;
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaserX3");
        laser1 = GameObject.Find("TopLaserX4");
        lasers[0] = laser;
        lasers[1] = laser1;
    }

    // Update is called once per frame
    void Update()
    {
        rotationConstant = GlobalValues.projectileSpeed * Mathf.PI / 720f;
        if (doIt)
        {
            if (timer <= 0)
            {
                r = Random.Range(0, 4);
                if (r == 0 || r == 1)
                {
                    MissionOperator.telegraphs[r].SetActive(true);
                    MissionOperator.telegraphs[r+2].SetActive(true);
                }
                else if(r == 2)
                {
                    MissionOperator.telegraphs[r].SetActive(true);
                    MissionOperator.telegraphs[r-1].SetActive(true);
                }
                else
                {
                    MissionOperator.telegraphs[r].SetActive(true);
                    MissionOperator.telegraphs[r - 3].SetActive(true);
                }
                
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                if (r == 0 || r == 1)
                {
                    MissionOperator.telegraphs[r].SetActive(false);
                    MissionOperator.telegraphs[r + 2].SetActive(false);
                }
                else if (r == 2)
                {
                    MissionOperator.telegraphs[r].SetActive(false);
                    MissionOperator.telegraphs[r - 1].SetActive(false);
                }
                else
                {
                    MissionOperator.telegraphs[r].SetActive(false);
                    MissionOperator.telegraphs[r - 3].SetActive(false);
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
            
            if (r == 0)
            {
                laser.transform.localPosition = new Vector3(0, 9);
                y = true;
                angle = 3 * Mathf.PI * 0.5f;

                laser1.transform.localPosition = new Vector3(9, 0);
                laser1.transform.Rotate(Vector3.back * 90);
                x2 = true;
                angle2 = Mathf.PI;
            }
            else if (r == 1)
            {
                laser.transform.localPosition = new Vector3(0, -9);
                laser.transform.Rotate(Vector3.forward * 180);
                y = true;
                angle = Mathf.PI * 0.5f;

                laser1.transform.localPosition = new Vector3(-9, 0);
                laser1.transform.Rotate(Vector3.forward * 90);
                x2 = true;
                angle2 = 0;
            }
            else if (r == 2)
            {
                laser.transform.localPosition = new Vector3(9, 0);
                laser.transform.Rotate(Vector3.back * 90);
                x = true;
                angle = Mathf.PI;

                laser1.transform.localPosition = new Vector3(0, -9);
                laser1.transform.Rotate(Vector3.forward * 180);
                y2 = true;
                angle2 = Mathf.PI * 0.5f;
            }
            else
            {
                laser.transform.localPosition = new Vector3(-9, 0);
                laser.transform.Rotate(Vector3.forward * 90);
                x = true;
                angle = 0;

                laser1.transform.localPosition = new Vector3(0, 9);
                y2 = true;
                angle2 = 3 * Mathf.PI * 0.5f;
            }
            doIt2 = false;
            moving = true;
        }
        else if (rotating)
        {
            arctime = arctime + rotationConstant;
            angle = angle + rotationConstant;
            angle2 = angle2 + rotationConstant;
            float x = Mathf.Cos(angle) * 9;
            float y = Mathf.Sin(angle) * 9;
            float x2 = Mathf.Cos(angle2) * 9;
            float y2 = Mathf.Sin(angle2) * 9;
            laser.transform.Rotate(Vector3.forward * (rotationConstant * (180f / Mathf.PI)));
            laser.transform.localPosition = new Vector2(x, y);
            laser1.transform.Rotate(Vector3.forward * (rotationConstant * (180f / Mathf.PI)));
            laser1.transform.localPosition = new Vector2(x2, y2);
            if (arctime > 2 * Mathf.PI)
            {
                arctime = 0;
                rotating = false;
                moving = true;
            }
        }
        else if (moving)
        {
            scaleFactor = scaleFactorConstant * GlobalValues.projectileSpeed / 18f;
            Vector2 scale = laser.transform.localScale;
            if (Mathf.Abs(scale.y) > 18)
            {
                for(int i=0; i<lasers.Length; i++)
                {
                    Vector2 pos = lasers[i].transform.localPosition;
                    lasers[i].transform.localPosition = pos;
                    pos.x = xs[i] ? -pos.x : pos.x;
                    pos.y = ys[i] ? -pos.y : pos.y;
                    lasers[i].transform.Rotate(Vector3.forward * 180);
                    lasers[i].transform.localPosition = pos;
                }
                scaleFactor = -scaleFactor;
                moving = false;
                scaleFactorConstant = -1;
                rotating = true;
            }
            foreach (GameObject lazer in lasers)
            {
                Vector2 scal = laser.transform.localScale;
                scal.y = scal.y + scaleFactor;
                lazer.transform.localScale = scal;
            }
            if (Mathf.Abs(scale.y) < 1)
            {
                moving = false;
                x = false;
                y = false;
                x2 = false;
                y2 = false;
                laser.transform.localScale = new Vector3(1, 1, 1);
                laser1.transform.localScale = new Vector3(1, 1, 1);
                angle = 0;
                angle2 = 0;
                scaleFactor = 0;
                scaleFactorConstant = 1;
                laser.transform.rotation = defaultRotation;
                laser1.transform.rotation = defaultRotation;
                MissionOperator.noPattern = true;
            }
        }
    }
}
