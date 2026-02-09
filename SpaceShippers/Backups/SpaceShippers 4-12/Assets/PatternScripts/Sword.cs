using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    public static bool doIt = false;
    static bool doIt2 = false;
    double timer = 0;
    static bool rotateBack = false;
    static bool rotateForward = false;
    static float i = 0;
    static float j = 0;
    static float k = 0;
    static float ki = 0;
    static int r = 0;
    GameObject sword, sword1, sword2, sword3;
    Rigidbody2D swordRB, sword1RB, sword2RB, sword3RB;
    GameObject[] swords = new GameObject[4];
    Rigidbody2D[] swordRBs = new Rigidbody2D[4];
    GameObject activeSword = null;
    Rigidbody2D activeSwordRB;
    Quaternion defaultRotation;
    Vector2[] finalPositions = new Vector2[4];
    Vector2 defaultVelocity = new Vector2(0, 0);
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
        Vector2 v0 = new Vector2(0, 5);
        Vector2 v1 = new Vector2(0, -5);
        Vector2 v2 = new Vector2(6, 0);
        Vector2 v3 = new Vector2(-6, 0);
        finalPositions[0] = v0;
        finalPositions[1] = v1;
        finalPositions[2] = v2;
        finalPositions[3] = v3;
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
            sword.SetActive(true);
            sword1.SetActive(true);
            sword2.SetActive(true);
            sword3.SetActive(true);
            sword.transform.localPosition = new Vector3(0, 9.5f);
            swordRB.velocity = new Vector2(0, -GlobalValues.projectileSpeed);
            sword1.transform.localPosition = new Vector3(0, -9.5f);
            sword1.transform.Rotate(Vector3.forward * 180);
            sword1RB.velocity = new Vector2(0, GlobalValues.projectileSpeed);
            sword2.transform.localPosition = new Vector3(10.5f, 0);
            sword2.transform.Rotate(Vector3.back * 90);
            sword2RB.velocity = new Vector2(-GlobalValues.projectileSpeed, 0);
            sword3.transform.localPosition = new Vector3(-10.5f, 0);
            sword3.transform.Rotate(Vector3.forward * 90);
            sword3RB.velocity = new Vector2(GlobalValues.projectileSpeed, 0);
            activeSword = swords[r];
            activeSwordRB = swordRBs[r];
            defaultVelocity = activeSwordRB.velocity;
            for (int i = 0; i < swords.Length; i++)
            {
                if (i != r)
                {
                    swordRBs[i].velocity = new Vector2(0, 0);
                    swords[i].SetActive(false);
                }
            }
            doIt2 = false;
        }
        else if(activeSword != null)
        {
            

            if ((activeSwordRB.velocity.y != 0 && Mathf.Abs(activeSword.transform.localPosition.y) < 5) || (activeSwordRB.velocity.x != 0 && Mathf.Abs(activeSword.transform.localPosition.x) < 6))
            {
                activeSwordRB.velocity = new Vector2(0, 0);
                activeSword.transform.localPosition = finalPositions[r];
                rotateBack = true;
            }
            else if (rotateBack && i <= 30)
            {
                activeSword.transform.Rotate(Vector3.back * MissionOperator.timeConstant);
                i=i+MissionOperator.timeConstant;
            }
            else if (rotateBack)
            {
                i = 0;
                rotateBack = false;
                rotateForward = true;
            }
            else if (rotateForward && j <= k)
            {
                activeSword.transform.Rotate(Vector3.forward * GlobalValues.projectileSpeed);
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
                activeSword = null;
                MissionOperator.noPattern = true;
            }
            else
            {
                Vector2 veloc = activeSwordRB.velocity;
                veloc.x = defaultVelocity.x == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity.x / Mathf.Abs(defaultVelocity.x);
                veloc.y = defaultVelocity.y == 0 ? 0 : GlobalValues.projectileSpeed * defaultVelocity.y / Mathf.Abs(defaultVelocity.y);
                activeSwordRB.velocity = veloc;
            }
        }
    }
}
