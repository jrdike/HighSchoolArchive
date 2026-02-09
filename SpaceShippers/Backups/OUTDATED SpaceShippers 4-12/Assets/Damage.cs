using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage : MonoBehaviour
{
    // Start is called before the first frame update
    PolygonCollider2D thisCollider;
    PolygonCollider2D playerCollider;
    static GameObject fullSpikeshield;
    GameObject[] spikeShield = new GameObject[8];
    static int[] healths = new int[8];
    PolygonCollider2D[] spikeShieldCollider = new PolygonCollider2D[8];
    public bool touchingPlayer = false;
    static bool spikeShieldactive = false;
    static bool initialized = false;
    bool notRemoved = true;
    void Start()
    {
        thisCollider = GetComponent<PolygonCollider2D>();
        playerCollider = GameObject.Find("Player").GetComponent<PolygonCollider2D>();
        fullSpikeshield = GameObject.Find("SpikeShield");
        for(int i=0; i<spikeShield.Length; i++)
        {
            spikeShield[i] = GameObject.Find("SpikeShield" + i);
            spikeShieldCollider[i] = spikeShield[i].GetComponent<PolygonCollider2D>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        

        notRemoved = true;
        if (spikeShieldactive)
        {
            fullSpikeshield.SetActive(true);
            if (initialized)
            {
                for(int i=0; i<spikeShield.Length; i++)
                {
                    spikeShield[i].SetActive(true);
                }
                initialized = false;
            }
            for (int i = 0; i < spikeShield.Length; i++)
            {
                if (spikeShield[i] != null)
                {
                    bool touchingSpike = thisCollider.IsTouching(spikeShieldCollider[i]);
                    if (touchingSpike)
                    {
                        healths[i]--;
                        if(healths[i] <= 0)
                        {
                            spikeShield[i].SetActive(false);
                            notRemoved = false;
                        }
                        
                    }
                }

            }
            bool allNull = true;
            foreach (GameObject spike in spikeShield)
            {
                if (spike != null)
                {
                    allNull = false;
                }
            }
            if (fullSpikeshield == null)
            {
                allNull = false;
            }
            if (allNull)
            {
                for (int i = 0; i < spikeShield.Length; i++)
                {
                    spikeShield[i].SetActive(true);
                }
                fullSpikeshield.SetActive(false);
                spikeShieldactive = false;
            }
            if (MissionOperator.m == null)
            {
                if (fullSpikeshield != null)
                {
                    for (int i = 0; i < spikeShield.Length; i++)
                    {
                        if (spikeShield[i] != null)
                        {
                            spikeShield[i].SetActive(false);
                        }
                    }
                    fullSpikeshield.SetActive(false);
                    spikeShieldactive = false;
                }
            }
        }
        else
        {
            if(fullSpikeshield != null)
            {
                fullSpikeshield.SetActive(false);
            }
            
        }
        touchingPlayer = thisCollider.IsTouching(playerCollider) && notRemoved;
        if (touchingPlayer)
        {
            MissionOperator.damage();
        }
    }

    public static void activateSpikeShield(int x)
    {
        fullSpikeshield.SetActive(true);
        spikeShieldactive = true;
        initialized = true;
        for(int i=0; i<healths.Length; i++)
        {
            healths[i] = x;
        }
    }
}
