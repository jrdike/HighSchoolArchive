using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiBoomerang : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    GameObject boomerang, boomerang1, boomerang2, boomerang3, player;
    GameObject[] boomerangs = new GameObject[4];
    
    int[]b = { -1, 1, 1, -1 };
    int[]xFactor = { 3, 3, 2, 2 };
    int[]yFactor = { 2, 2, 3, 3 };
    float[]arctime = { 0, 0, 0, 0 };
    float[]relX = { 0, 0, -3, 3 };
    float[]relY = { -2, 2, 0, 0 };

    float[]angle = { 0, 0, 0, 0 };
    int[] s = { 0, 0, 0, 0 };
    Vector2[]startPoint = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    Vector2[]endPoint = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0) };
    static bool[] forward = { false, false, false, false };
    static bool[] arcing = { false, false, false, false };
    static bool[] returning = { false, false, false, false };
    static bool[] dones = { false, false, false, false };
    Quaternion defaultRotation = new Quaternion(0, 0, 0, 0);
    // Start is called before the first frame update
    void Start()
    {
        boomerang = GameObject.Find("Boomerang");
        boomerang1 = GameObject.Find("Boomerang1");
        boomerang2 = GameObject.Find("Boomerang2");
        boomerang3 = GameObject.Find("Boomerang3");
        boomerangs[0] = boomerang;
        boomerangs[1] = boomerang1;
        boomerangs[2] = boomerang2;
        boomerangs[3] = boomerang3;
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
            for(int r = 0; r < boomerangs.Length; r++)
            {
                boomerangs[r].transform.localRotation = defaultRotation;
                boomerangs[r].transform.localScale = new Vector3(2, 2, 1);
                s[r] = Random.Range(-1, 2);
                bool notzero = true;
                while (notzero)
                {
                    s[r] = s[r] != Mathf.Abs(1) ? Random.Range(-1, 2) : s[r];
                    notzero = s[r] != Mathf.Abs(1) ? true : false;
                }
                if (r == 0)
                {
                    startPoint[r] = new Vector2(Random.Range(-6.9f, 6.9f), 7);
                    endPoint[r] = new Vector2(s[r] * 3, -2);
                }
                else if (r == 1)
                {
                    startPoint[r] = new Vector2(Random.Range(-6.9f, 6.9f), -7);
                    endPoint[r] = new Vector2(s[r] * 3, 2);
                }
                else if (r == 2)
                {
                    startPoint[r] = new Vector2(8, Random.Range(-5.9f, 5.9f));
                    endPoint[r] = new Vector2(-3, s[r] * 3);
                }
                else
                {
                    startPoint[r] = new Vector2(-8, Random.Range(-5.9f, 5.9f));
                    endPoint[r] = new Vector2(3, s[r] * 3);
                }
                boomerangs[r].transform.localPosition = startPoint[r];
                forward[r] = true;
            }
            doIt2 = false;
        }
        else
        {
            for(int r=0; r<boomerangs.Length; r++)
            {
                if (forward[r])
                {
                    boomerangs[r].transform.localPosition = Vector3.MoveTowards(boomerangs[r].transform.localPosition, endPoint[r], GlobalValues.projectileSpeed / 18f);
                    boomerangs[r].transform.Rotate(Vector3.forward * GlobalValues.projectileSpeed);
                    if (Vector3.Distance(boomerangs[r].transform.localPosition, endPoint[r]) < 0.001 && returning[r])
                    {
                        boomerangs[r].transform.localPosition = endPoint[r];
                        forward[r] = false;
                        returning[r] = false;
                        dones[r] = true;
                    }
                    else if (Vector3.Distance(boomerangs[r].transform.localPosition, endPoint[r]) < 0.001)
                    {
                        boomerangs[r].transform.localPosition = endPoint[r];
                        forward[r] = false;
                        arcing[r] = true;
                        float miniAngle = -b[r] * s[r] * Mathf.PI * 0.5f;
                        if (r == 0)
                        {
                            angle[r] = Mathf.PI * -0.5f + miniAngle;
                        }
                        else if (r == 1)
                        {
                            angle[r] = Mathf.PI * 0.5f + miniAngle;
                        }
                        else if (r == 2)
                        {
                            angle[r] = Mathf.PI + miniAngle;
                        }
                        else
                        {
                            angle[r] = 0 + miniAngle;
                        }
                    }
                }
                else if (arcing[r])
                {
                    boomerangs[r].transform.Rotate(Vector3.forward * 2 * GlobalValues.projectileSpeed);
                    if(MissionOperator.m != null)
                    {
                        arctime[r] = arctime[r] + MissionOperator.m.getDifficulty() * Mathf.PI / 54;
                        angle[r] = angle[r] + MissionOperator.m.getDifficulty() * Mathf.PI / 54 * b[r] * s[r];
                    }

                    float x = relX[r] + Mathf.Cos(angle[r]) * xFactor[r];
                    float y = relY[r] + Mathf.Sin(angle[r]) * yFactor[r];
                    boomerangs[r].transform.localPosition = new Vector2(x, y);

                    if (arctime[r] > Mathf.PI)
                    {
                        arctime[r] = 0;
                        arcing[r] = false;
                        forward[r] = true;
                        returning[r] = true;
                        endPoint[r] = startPoint[r];
                        startPoint[r] = boomerangs[r].transform.localPosition;
                    }
                }
            }
            bool allDone = true;
            foreach(bool done in dones)
            {
                if (!done)
                {
                    allDone = false;
                }
            }

            if (allDone)
            {
                for(int i=0; i<4; i++)
                {
                    dones[i] = false;
                }
                MissionOperator.noPattern = true;
            }
        }
    }
}
