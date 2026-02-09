using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    // Start is called before the first frame update
    static ArrayList shipInv = new ArrayList();
    static ArrayList upgradeInv = new ArrayList();
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public static void addUpgrade(Upgrade u)
    {
        upgradeInv.Add(u);
    }
    public static void addShip(Ship s)
    {
        shipInv.Add(s);
    }
    public static Upgrade getUpgrade(int i)
    {
        return upgradeInv[i] as Upgrade;
    }
    public static Ship getShip(int i)
    {
        return shipInv[i] as Ship;
    }
    public static void removeUpgrade(int i)
    {
        upgradeInv.RemoveAt(i);
        
    }
    public static void removeShip(int i)
    {
        shipInv.RemoveAt(i);
    }
    public static int numShips()
    {
        return shipInv.Count;
    }
    public static int numUpgrades()
    {
        return upgradeInv.Count;
    }
    public static Ship getActiveShip()
    {
        if(shipInv.Count == 0)
        {
            return null;
        }
        else
        {
            for(int i = 0; i < shipInv.Count; i++)
            {
                Ship s = shipInv[i] as Ship;
                if (s.isActive())
                {
                    return s;
                }
            }
            Ship a = shipInv[0] as Ship;
            a.setActive(true);
            return a as Ship;
        }
    }

    public static void clearInventory()
    {
        shipInv.Clear();
        upgradeInv.Clear();
    }
}
