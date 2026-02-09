using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WealthManager : MonoBehaviour
{
    // Start is called before the first frame update
    static long networth;
    static long loss;
    void Start()
    {
        networth = 10000000000;
        loss = 0;
    }

    public static void setWealth(long x)
    {
        networth = x;
    }
    public static void addWealth(long x)
    {
        networth = networth + x;
    }
    public static long getWealth()
    {
        return networth;
    }
    public static void setLoss(long x)
    {
        loss = x;
    }
    public static void addLoss(long x)
    {
        loss = loss + x;
    }
    public static long getLoss()
    {
        return loss;
    }

    // Update is called once per frame
    void Update()
    {    
    }
}
