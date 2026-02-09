using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    GameObject laser;
    Quaternion defaultRotation = new Quaternion(0, 0, 0, 0);
    float scaleFactor = 0;
    bool x = false;
    bool y = false;
    bool moving = false;
    bool rotating = false;
    float angle = 0;
    float arctime = 0;
    float rotationConstant = 0;
    float scaleFactorConstant = 1;
    Vector2 start = new Vector2(0, 0);
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaserX");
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
                laser.transform.localPosition = new Vector3(0, 9);
                y = true;
                angle = 3 * Mathf.PI * 0.5f;
            }
            else if (r == 1)
            {
                laser.transform.localPosition = new Vector3(0, -9);
                laser.transform.Rotate(Vector3.forward * 180);
                y = true;
                angle = Mathf.PI * 0.5f;
            }
            else if (r == 2)
            {
                laser.transform.localPosition = new Vector3(9, 0);
                laser.transform.Rotate(Vector3.back * 90);
                x = true;
                angle = Mathf.PI;
            }
            else
            {
                laser.transform.localPosition = new Vector3(-9, 0);
                laser.transform.Rotate(Vector3.forward * 90);
                x = true;
                angle = 0;
            }
            start = laser.transform.localPosition;
            doIt2 = false;
            moving = true;
        }
        else if (rotating)
        {
            arctime = arctime + rotationConstant;
            angle = angle + rotationConstant;
            float x = Mathf.Cos(angle) * 9;
            float y = Mathf.Sin(angle) * 9;
            laser.transform.Rotate(Vector3.forward * (rotationConstant * (180f / Mathf.PI)));
            laser.transform.localPosition = new Vector2(x, y);
            if (arctime > 2 * Mathf.PI)
            {
                arctime = 0;
                rotating = false;
                moving = true;
            }
        }
        else if (moving)
        {
            scaleFactor = (GlobalValues.projectileSpeed / 18f) * scaleFactorConstant;
            Vector2 scale = laser.transform.localScale;
            scale.y = scale.y + scaleFactor;
            if (Mathf.Abs(scale.y) > 18)
            {
                Vector2 pos = laser.transform.localPosition;
                laser.transform.localPosition = pos;
                pos.x = x ? -pos.x : pos.x;
                pos.y = y ? -pos.y : pos.y;
                laser.transform.Rotate(Vector3.forward * 180);
                laser.transform.localPosition = pos;
                scaleFactor = -scaleFactor;
                scaleFactorConstant = -1;
                moving = false;
                rotating = true;
            }
            laser.transform.localScale = scale;
            if (Mathf.Abs(scale.y) < 1)
            {
                scaleFactorConstant = 1;
                moving = false;
                x = false;
                y = false;
                laser.transform.localScale = new Vector3(1, 1, 1);
                angle = 0;
                scaleFactor = 0;
                laser.transform.rotation = defaultRotation;
                MissionOperator.noPattern = true;
            }
        }
    }
}
