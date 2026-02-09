using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleRotatingLaser : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    GameObject laser, laser2, field;
    Quaternion defaultRotation = new Quaternion(0, 0, 0, 0);
    float scaleFactor = 0;
    bool Bigx = false;
    bool Bigy = false;
    bool moving = false;
    bool rotating = false;
    float angle = 0;
    float arctime = 0;
    float rotationConstant = 0;
    float relX = 0;
    float relY = 0;
    float scaleFactorConstant = 1;
    // Start is called before the first frame update
    void Start()
    {
        laser = GameObject.Find("TopLaserX1");
        laser2 = GameObject.Find("TopLaserX2");
        field = GameObject.Find("ProjectileField");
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
            laser2.transform.parent = laser.transform;
            laser2.transform.localPosition = new Vector2(4, 0);
            scaleFactor = GlobalValues.projectileSpeed / 18f;
            if (r == 0)
            {
                laser.transform.localPosition = new Vector3(-2, 10);
                Bigy = true;
                angle = 3 * Mathf.PI * 0.5f;
                relX = 2;
            }
            else if (r == 1)
            {
                laser.transform.localPosition = new Vector3(2, -10);
                laser.transform.Rotate(Vector3.forward * 180);
                Bigy = true;
                angle = Mathf.PI * 0.5f;
                relX = -2;
            }
            else if (r == 2)
            {
                laser.transform.localPosition = new Vector3(10, 2);
                laser.transform.Rotate(Vector3.back * 90);
                Bigx = true;
                angle = Mathf.PI;
                relY = -2;
            }
            else
            {
                laser.transform.localPosition = new Vector3(-10, -2);
                laser.transform.Rotate(Vector3.forward * 90);
                relY = 2;
                Bigx = true;
                angle = 0;
            }
            doIt2 = false;
            moving = true;
        }
        else if (rotating)
        {

            arctime = arctime + rotationConstant;
            angle = angle + rotationConstant;
            float x = relX + Mathf.Cos(angle) * 10;
            float y = relY + Mathf.Sin(angle) * 10;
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
            scaleFactor = GlobalValues.projectileSpeed / 18f * scaleFactorConstant;
            Vector2 scale = laser.transform.localScale;
            scale.y = scale.y + scaleFactor;
            if (Mathf.Abs(scale.y) > 20)
            {
                Vector2 pos = laser.transform.localPosition;
                laser.transform.localPosition = pos;
                pos.x = Bigx ? -pos.x : pos.x + 2 * relX;
                pos.y = Bigy ? -pos.y : pos.y + 2 * relY;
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
                relX = 0;
                relY = 0;
                Bigx = false;
                Bigy = false;
                laser.transform.localScale = new Vector3(1, 1, 1);
                angle = 0;
                scaleFactor = 0;
                laser.transform.rotation = defaultRotation;
                laser2.transform.parent = field.transform;
                laser2.transform.position = new Vector2(100, 100);
                MissionOperator.noPattern = true;
            }
        }
    }
}
