using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WealthManager : MonoBehaviour
{
    // Start is called before the first frame update
    static long networth = GlobalValues.startingWealth;
    static long loss;
    void Start()
    {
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
    public static long getWealthAbs()
    {
        return Math.Abs(networth);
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
        checkLoss();
        if (Input.GetKeyUp(KeyCode.P) && (ClickScript.x == 0 || ClickScript.x == 1) && GlobalValues.wealthAdding)
        {
            addWealth(100000);
        }
    }

    public static void checkLoss()
    {
        loss = 0;
        for (int i = 0; i < InventoryManager.upgradeInv.Count; i++)
        {
            Upgrade u = InventoryManager.upgradeInv[i] as Upgrade;
            loss = loss + u.getLoss();
        }
        for (int i = 0; i < InventoryManager.shipInv.Count; i++)
        {
            Ship s = InventoryManager.shipInv[i] as Ship;
            for (int j = 0; j < s.crewMembers.Length; j++)
            {
                Upgrade u = s.crewMembers[j] as Upgrade;
                if (u != null)
                {
                    loss = loss + u.getLoss();
                }
            }
        }
    }
}
