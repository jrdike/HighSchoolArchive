using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static ArrayList shipInv = new ArrayList();
    public static ArrayList upgradeInv = new ArrayList();
    int storedturn = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int turn = TurnManager.getTurn();
        if(storedturn != turn)
        {
            storedturn = turn;
            degrade();
        }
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
    public static void removeActiveShip()
    {
        for (int i = 0; i < shipInv.Count; i++)
        {
            Ship s = shipInv[i] as Ship;
            if (s.isActive())
            {
                removeShip(i);
            }
        }
    }

    public static void clearInventory()
    {
        shipInv.Clear();
        upgradeInv.Clear();
    }

    public static void degrade()
    {
        for(int i = 0; i < shipInv.Count; i++)
        {
            Ship s = shipInv[i] as Ship;
            int r = s.getReliability();
            int c = s.getCleanliness();
            s.decreaseStarVal();
            for(int j = 0; j < s.nonActiveUpgrades.Length; j++)
            {
                Upgrade u = s.nonActiveUpgrades[j] as Upgrade;
                if(u != null)
                {
                    u.decreaseStarVal(0.3 - (0.3 * (r / 500)));
                }
            }
            for (int j = 0; j < s.crewMembers.Length; j++)
            {
                Upgrade u = s.crewMembers[j] as Upgrade;
                if(u != null)
                {
                    u.decreaseStarVal(0.3 - (0.3 * (c / 500)));
                }
            }
            for (int j = 0; j < s.activeUpgrades.Length; j++)
            {
                Upgrade u = s.activeUpgrades[j] as Upgrade;
                if(u != null)
                {
                    u.decreaseStarVal(0.3 - (0.3 * (r / 500)));
                }
            }
        }
        for(int i = 0; i < upgradeInv.Count; i++)
        {
            Upgrade u = upgradeInv[i] as Upgrade;
            u.decreaseStarVal(0.33);
        }
    }
}
