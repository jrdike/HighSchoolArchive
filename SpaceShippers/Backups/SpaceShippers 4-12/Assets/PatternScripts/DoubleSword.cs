using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleSword : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    static bool rotateBack = false;
    static bool rotateForward = false;
    static float i = 0;
    static float j = 0;
    static float k = 0;
    static float ki = 0;
    static int r = -1;
    GameObject sword, sword1, sword2, sword3;
    Rigidbody2D swordRB, sword1RB, sword2RB, sword3RB;
    GameObject[] swords = new GameObject[4];
    Rigidbody2D[] swordRBs = new Rigidbody2D[4];
    Vector2[] defaultVelocity = { new Vector2(0, -GlobalValues.projectileSpeed), new Vector2(0, GlobalValues.projectileSpeed), new Vector2(-GlobalValues.projectileSpeed, 0), new Vector2(GlobalValues.projectileSpeed, 0) };
    Quaternion defaultRotation;
    // Start is called before the first frame update
    void Start()
    {
        sword = GameObject.Find("Sword");
        swordRB = sword.GetComponent<Rigidbody2D>();
        sword1 = GameObject.Find("Sword1");
        sword1RB = sword1.GetComponent<Rigidbody2D>();
        sword2 = GameObject.Find("Sword2");
        sword2RB = sword2.GetComponent<Rigidbody2D>();
        sword3 = GameObject.Find("Sword3");
        sword3RB = sword3.GetComponent<Rigidbody2D>();
        swords[0] = sword;
        swords[1] = sword1;
        swords[2] = sword2;
        swords[3] = sword3;
        swordRBs[0] = swordRB;
        swordRBs[1] = sword1RB;
        swordRBs[2] = sword2RB;
        swordRBs[3] = sword3RB;
        defaultRotation = sword.transform.rotation;
        foreach (GameObject swordx in swords)
        {
            swordx.transform.rotation = defaultRotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        k = GlobalValues.projectileSpeed == 0 ? 180000000 : 180 / GlobalValues.projectileSpeed;
        if (doIt)
        {
            if (timer <= 0)
            {
                r = Random.Range(0, 2);
                MissionOperator.telegraphs[r*2].SetActive(true);
                MissionOperator.telegraphs[r * 2 + 1].SetActive(true);
                timer = 0.01;
            }
            else if (timer >= 0.5)
            {
                doIt = false;
                MissionOperator.telegraphs[r * 2].SetActive(false);
                MissionOperator.telegraphs[r * 2 + 1].SetActive(false);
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
            sword.SetActive(true);
            sword1.SetActive(true);
            sword2.SetActive(true);
            sword3.SetActive(true);
            if (r == 0)
            {
                sword.SetActive(true);
                sword1.SetActive(true);
                sword.transform.localPosition = new Vector3(0, 9.5f);
                swordRB.velocity = new Vector2(0, -GlobalValues.projectileSpeed);
                sword1.transform.localPosition = new Vector3(0, -9.5f);
                sword1.transform.Rotate(Vector3.forward * 180);
                sword1RB.velocity = new Vector2(0, GlobalValues.projectileSpeed);
                sword2.SetActive(false);
                sword3.SetActive(false);
            }
            else
            {
                sword2.SetActive(true);
                sword3.SetActive(true);
                sword2.transform.localPosition = new Vector3(10.5f, 0);
                sword2.transform.Rotate(Vector3.back * 90);
                sword2RB.velocity = new Vector2(-GlobalValues.projectileSpeed, 0);
                sword3.transform.localPosition = new Vector3(-10.5f, 0);
                sword3.transform.Rotate(Vector3.forward * 90);
                sword3RB.velocity = new Vector2(GlobalValues.projectileSpeed, 0);
                sword.SetActive(false);
                sword1.SetActive(false);
            }
            doIt2 = false;
        }
        else if(r >= 0)
        {
            if (r == 0)
            {
                if (swordRB.velocity.y != 0 && sword.transform.localPosition.y < 5)
                {
                    foreach (Rigidbody2D swordxRB in swordRBs)
                    {
                        if (swordxRB != null)
                        {
                            swordxRB.velocity = new Vector2(0, 0);
                        }
                    }
                    sword.transform.localPosition = new Vector2(0, 5);
                    sword1.transform.localPosition = new Vector2(0, -5);
                    rotateBack = true;
                }
                else if (rotateBack && i <= 30)
                {
                    foreach (GameObject swordx in swords)
                    {
                        if (swordx != null)
                        {
                            swordx.transform.Rotate(Vector3.back * MissionOperator.timeConstant);
                        }
                    }
                    i = i + MissionOperator.timeConstant;
                }
                else if (rotateBack)
                {
                    i = 0;
                    rotateBack = false;
                    rotateForward = true;
                }
                else if (rotateForward && j <= k)
                {
                    foreach (GameObject swordx in swords)
                    {
                        if (swordx != null)
                        {
                            swordx.transform.Rotate(Vector3.forward * GlobalValues.projectileSpeed);
                        }
                    }
                    j++;
                }
                else if (rotateForward)
                {
                    rotateForward = false;
                    j = 0;
                    sword.SetActive(true);
                    sword1.SetActive(true);
                    sword2.SetActive(true);
                    sword3.SetActive(true);
                    foreach (GameObject swordx in swords)
                    {
                        swordx.transform.rotation = defaultRotation;
                        swordx.transform.localPosition = new Vector2(10, 10);
                    }
                    r = -1;
                    MissionOperator.noPattern = true;
                }
                else
                {
                    for (int i = 0; i < swordRBs.Length; i++)
                    {
                        if(swords[i] != null)
                        {
                            Vector2 veloc = swordRBs[i].velocity;
                            veloc.x = defaultVelocity[i].x == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].x / Mathf.Abs(defaultVelocity[i].x);
                            veloc.y = defaultVelocity[i].y == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].y / Mathf.Abs(defaultVelocity[i].y);
                            swordRBs[i].velocity = veloc;
                        }
                        
                    }
                }
            }
            else if(r > 0)
            {
                if (sword2RB.velocity.x != 0 && sword2.transform.localPosition.x < 6)
                {
                    foreach (Rigidbody2D swordxRB in swordRBs)
                    {
                        if(swordxRB != null)
                        {
                            swordxRB.velocity = new Vector2(0, 0);
                        }
                    }
                    sword2.transform.localPosition = new Vector2(6, 0);
                    sword3.transform.localPosition = new Vector2(-6, 0);
                    rotateBack = true;
                }
                else if (rotateBack && i <= 30)
                {
                    foreach (GameObject swordx in swords)
                    {
                        if(swordx != null)
                        {
                            swordx.transform.Rotate(Vector3.back);
                        }
                    }
                    i++;
                }
                else if (rotateBack)
                {
                    i = 0;
                    rotateBack = false;
                    rotateForward = true;
                }
                else if (rotateForward && j <= k)
                {
                    foreach (GameObject swordx in swords)
                    {
                        if(swordx != null)
                        {
                            swordx.transform.Rotate(Vector3.forward * GlobalValues.projectileSpeed);
                        }
                    }
                    j++;
                }
                else if (rotateForward)
                {
                    rotateForward = false;
                    j = 0;
                    sword.SetActive(true);
                    sword1.SetActive(true);
                    sword2.SetActive(true);
                    sword3.SetActive(true);
                    foreach (GameObject swordx in swords)
                    {
                        swordx.transform.rotation = defaultRotation;
                        swordx.transform.localPosition = new Vector2(10, 10);
                    }
                    r = -1;
                    MissionOperator.noPattern = true;
                }
                else
                {
                    for (int i = 0; i < swordRBs.Length; i++)
                    {
                        if (swords[i] != null)
                        {
                            Vector2 veloc = swordRBs[i].velocity;
                            veloc.x = defaultVelocity[i].x == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].x / Mathf.Abs(defaultVelocity[i].x);
                            veloc.y = defaultVelocity[i].y == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity[i].y / Mathf.Abs(defaultVelocity[i].y);
                            swordRBs[i].velocity = veloc;
                        }

                    }
                }
            }
            else
            {
                sword.SetActive(true);
                sword1.SetActive(true);
                sword2.SetActive(true);
                sword3.SetActive(true);
                foreach (GameObject swordx in swords)
                {
                    swordx.SetActive(true);
                }
            }
        }
        else
        {
            sword.SetActive(true);
            sword1.SetActive(true);
            sword2.SetActive(true);
            sword3.SetActive(true);
            foreach (GameObject swordx in swords)
            {
                swordx.SetActive(true);
            }
        }
    }
}
