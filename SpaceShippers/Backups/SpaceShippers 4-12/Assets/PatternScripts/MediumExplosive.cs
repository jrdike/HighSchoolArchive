using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MediumExplosive : MonoBehaviour
{
    public static bool doIt = false;
    bool doIt2 = false;
    int r = 0;
    double timer = 0;
    static bool explode = false;
    static bool going = false;
    Vector2 startPoint = new Vector2(0, 0);
    Vector2 endPoint = new Vector2(0, 0);
    int i = 16;
    int j = 0;
    GameObject explosive;
    // Start is called before the first frame update
    void Start()
    {
        explosive = GameObject.Find("Explosive");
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
            explosive.transform.localScale = new Vector3(0.3f, 0.3f, 1);
            if (r == 0)
            {
                startPoint = new Vector2(Random.Range(-6.9f, 6.9f), 6);
            }
            else if (r == 1)
            {
                startPoint = new Vector2(Random.Range(-6.9f, 6.9f), -6);
            }
            else if (r == 2)
            {
                startPoint = new Vector2(7, Random.Range(-5.9f, 5.9f));
            }
            else
            {
                startPoint = new Vector2(-7, Random.Range(-5.9f, 5.9f));
            }
            explosive.transform.localPosition = startPoint;
            float xFinal = Random.Range(-2.75f, 2.75f);
            float yFinal = Random.Range(-1.75f, 1.75f);
            endPoint = new Vector2(xFinal, yFinal);
            doIt2 = false;
            going = true;
        }
        else if (going && !explode)
        {
            explosive.transform.localPosition = Vector3.MoveTowards(explosive.transform.localPosition, endPoint, GlobalValues.projectileSpeed / 18f);
            if (Vector3.Distance(explosive.transform.localPosition, endPoint) < 0.1)
            {
                explosive.transform.localPosition = endPoint;
                explode = true;
            }
        }
        else if (going && explode)
        {
            if(j < 15)
            {
                j++;
            }
            else
            {
                Vector2 scale = explosive.transform.localScale;
                scale.x = scale.x + GlobalValues.projectileSpeed / 36f;
                scale.y = scale.y + GlobalValues.projectileSpeed / 36f;
                explosive.transform.localScale = scale;
                if (scale.x > 6)
                {
                    explosive.transform.localScale = new Vector2(6, 6);
                    going = false;
                    explode = false;
                    j = 0;
                    i = 0;
                }
            }
        }
        else if (i < 15)
        {
            i++;
        }
        else if (i == 15)
        {
            i = 16;
            explosive.transform.localPosition = new Vector2(0, 17);
            MissionOperator.noPattern = true;
        }
    }
}
