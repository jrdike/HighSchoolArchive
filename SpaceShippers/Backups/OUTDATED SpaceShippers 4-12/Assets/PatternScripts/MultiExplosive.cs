using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiExplosive : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    double timer = 0;
    bool totalDone = true;
    bool[] explodes = { false, false, false, false };
    bool[] goings = { false, false, false, false };
    bool[] dones = { false, false, false, false };
    static Vector2[] startPoints = { new Vector2(0, 0), new Vector2(0, 0), new Vector2(0,0), new Vector2(0,0) };
    static Vector2[] endPoints = startPoints;
    int[] ize = { 16, 16, 16, 16 };
    GameObject explosive;
    GameObject explosive1;
    GameObject explosive2;
    GameObject explosive3;
    GameObject[] explosives = new GameObject[4];
    // Start is called before the first frame update
    void Start()
    {
        explosive = GameObject.Find("Explosive");
        explosive1 = GameObject.Find("Explosive1");
        explosive2 = GameObject.Find("Explosive2");
        explosive3 = GameObject.Find("Explosive3");
        explosives[0] = explosive;
        explosives[1] = explosive1;
        explosives[2] = explosive2;
        explosives[3] = explosive3;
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
            totalDone = false;
            bool touching = true;
            while (touching)
            {
                for (int i = 0; i < explosives.Length; i++)
                {
                    explosives[i].transform.localScale = new Vector3(0.3f, 0.3f, 1);
                    int r = Random.Range(0, 4);
                    if (r == 0)
                    {
                        startPoints[i] = new Vector2(Random.Range(-6.9f, 6.9f), 6);
                    }
                    else if (r == 1)
                    {
                        startPoints[i] = new Vector2(Random.Range(-6.9f, 6.9f), -6);
                    }
                    else if (r == 2)
                    {
                        startPoints[i] = new Vector2(7, Random.Range(-5.9f, 5.9f));
                    }
                    else
                    {
                        startPoints[i] = new Vector2(-7, Random.Range(-5.9f, 5.9f));
                    }
                    explosives[i].transform.localPosition = startPoints[i];
                    float xFinal = Random.Range(-4.25f, 4.25f);
                    float yFinal = Random.Range(-3.25f, 3.25f);
                    endPoints[i] = new Vector2(xFinal, yFinal);
                    goings[i] = true;
                }
                if (d(0,1) >= 3.535 && d(0,2) >= 3.535 && d(0,3) >= 3.535 && d(1,2) >= 3.535 && d(1,3) >= 3.535 && d(2,3) >= 3.535)
                {
                    touching = false;
                }
            }

            doIt2 = false;
        }
        else if (!totalDone)
        {
            for (int i = 0; i < explosives.Length; i++)
            {
                if (goings[i] && !explodes[i])
                {
                    explosives[i].transform.localPosition = Vector3.MoveTowards(explosives[i].transform.localPosition, endPoints[i], GlobalValues.projectileSpeed / 18f);
                    if (Vector3.Distance(explosives[i].transform.localPosition, endPoints[i]) < 0.1)
                    {
                        explosives[i].transform.localPosition = endPoints[i];
                        explodes[i] = true;
                    }
                }
                else if (goings[i] && explodes[i])
                {
                    Vector2 scale = explosives[i].transform.localScale;
                    scale.x = scale.x + GlobalValues.projectileSpeed / 60f;
                    scale.y = scale.y + GlobalValues.projectileSpeed / 60f;
                    explosives[i].transform.localScale = scale;
                    if (scale.x > 3)
                    {
                        explosives[i].transform.localScale = new Vector2(3, 3);
                        goings[i] = false;
                        explodes[i] = false;
                        ize[i] = 0;
                    }
                }
                else if (ize[i] < 15)
                {
                    ize[i]++;
                }
                else if (ize[i] == 15)
                {
                    ize[i] = 16;
                    explosives[i].transform.localPosition = new Vector2(0, 17);
                    dones[i] = true;
                }
            }
            bool tempTotalDone = true;
            foreach (bool done in dones)
            {
                if (!done)
                {
                    tempTotalDone = false;
                }
            }
            if (tempTotalDone)
            {
                for (int i = 0; i < dones.Length; i++)
                {
                    dones[i] = false;
                }
                totalDone = true;
                MissionOperator.noPattern = true;
            }
        }

    }

    static float d(int index1, int index2)
    {
        return Vector3.Distance(endPoints[index1], endPoints[index2]);
    }
}
