using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship
{
    int ID;
    int starValue;
    double dStarvalue;
    Sprite sprite;
    int value;
    string name;
    int[] startingValues = { 5000, 10000, 25000, 40000, 75000, 150000 };
    int speed, shielding, reliability, storage, cleanliness;
    int[] startingSpeed = { 50, 85, 30, 25, 50, 100 };
    int[] startingShielding = { 50, 25, 50, 75, 60, 100 };
    int[] startingReliability = { 40, 50, 50, 35, 20, 60 };
    int[] startingStorage = { 40, 20, 85, 55, 35, 75 };
    int[] startingCleanliness = { 50, 45, 35, 35, 85, 75 };
    bool active;
    public Upgrade[] nonActiveUpgrades;
    public Upgrade[] crewMembers;
    public Upgrade[] activeUpgrades;
    public bool zeroSpeed = false;
    public Ship(int inID)
    {
        if(inID == 0)
        {
            name = "Old Reliable";
            sprite = Resources.Load<Sprite>("OlReliable");
            nonActiveUpgrades = new Upgrade[1];
            crewMembers = new Upgrade[2];
            activeUpgrades = new Upgrade[1];
        }
        else if(inID == 1)
        {
            name = "Speed Demon";
            sprite = Resources.Load<Sprite>("SpeedDemon");
            nonActiveUpgrades = new Upgrade[1];
            crewMembers = new Upgrade[1];
            activeUpgrades = new Upgrade[1];
        }
        else if(inID == 2)
        {
            name = "Space Truck";
            sprite = Resources.Load<Sprite>("SpaceTruck");
            nonActiveUpgrades = new Upgrade[2];
            crewMembers = new Upgrade[3];
            activeUpgrades = new Upgrade[1];
        }
        else if(inID == 3)
        {
            name = "Heavy Hitter";
            sprite = Resources.Load<Sprite>("HeavyHitter");
            nonActiveUpgrades = new Upgrade[2];
            crewMembers = new Upgrade[3];
            activeUpgrades = new Upgrade[1];
        }
        else if(inID == 4)
        {
            name = "Elite Transport Unit";
            sprite = Resources.Load<Sprite>("EliteTransportUnit");
            nonActiveUpgrades = new Upgrade[1];
            crewMembers = new Upgrade[3];
            activeUpgrades = new Upgrade[2];
        }
        else if(inID == 5)
        {
            name = "Heaven's Chariot";
            sprite = Resources.Load<Sprite>("HeavonsChariot");
            nonActiveUpgrades = new Upgrade[2];
            crewMembers = new Upgrade[3];
            activeUpgrades = new Upgrade[3];
        }
        else
        {
            name = "Old Reliable";
            sprite = Resources.Load<Sprite>("OlReliable.png");
            nonActiveUpgrades = new Upgrade[1];
            crewMembers = new Upgrade[2];
            activeUpgrades = new Upgrade[1];
        }
        active = false;
        ID = inID;
        double starDetermination = Random.Range(0, 101);
        if(starDetermination > 99)
        {
            starValue = 5;
        }else if(starDetermination > 85)
        {
            starValue = 4;
        }else if(starDetermination > 60)
        {
            starValue = 3;
        }else if(starDetermination > 20)
        {
            starValue = 2;
        }
        else
        {
            starValue = 1;
        }
        dStarvalue = starValue + 0.99;

        value = startingValues[ID] * starValue;
        speed = startingSpeed[ID] * starValue;
        shielding = startingShielding[ID] * starValue;
        reliability = startingReliability[ID] * starValue;
        storage = startingStorage[ID] * starValue;
        cleanliness = startingCleanliness[ID] * starValue;

        
    }
    public void setActive(bool x)
    {
        active = x;
    }
    public bool isActive()
    {
        return active;
    }
    public void addSpeed(int x)
    {
        speed = speed + x;
    }
    public void addShielding(int x)
    {
        shielding = shielding + x;
    }
    public void addReliability(int x)
    {
        reliability = reliability + x;
    }
    public void addStorage(int x)
    {
        storage = storage + x;
    }
    public void addCleanliness(int x)
    {
        cleanliness = cleanliness + x;
    }
    public Sprite getSprite()
    {
        return sprite;
    }
    public string getName()
    {
        return name;
    }
    public int getStarValue()
    {
        return starValue;
    }
    public int getValue()
    {
        return value;
    }
    public int getSpeed()
    {
        return speed;
    }
    public int getShielding()
    {
        return shielding;
    }
    public int getReliability()
    {
        return reliability;
    }
    public int getStorage()
    {
        return storage;
    }
    public int getCleanliness()
    {
        return cleanliness;
    }
    public void makeBetter()
    {
        if(starValue < 5 && WealthManager.getWealth() - 2 * value >= 0)
        {
            starValue++;
            dStarvalue = starValue + 0.99;
            WealthManager.addWealth(-2 * value);
            value = value + startingValues[ID];
            speed = startingSpeed[ID] * starValue;
            shielding = startingShielding[ID] * starValue;
            reliability = startingReliability[ID] * starValue;
            storage = startingStorage[ID] * starValue;
            cleanliness = startingCleanliness[ID] * starValue;
        }
    }
    public int getNumUpgrades()
    {
        return nonActiveUpgrades.Length;
    }
    public int getCrew()
    {
        return crewMembers.Length;
    }
    public int getActivatables()
    {
        return activeUpgrades.Length;
    }
    public void setValue(long x)
    {
        value = (int)x;
    }
    public void setStarValue(int x)
    {
        if(x <= 5)
        {
            starValue = x;
            dStarvalue = starValue + 0.99;
        }
    }
    public void setUpgrade(int i, Upgrade u)
    {
        nonActiveUpgrades[i] = u;
    } 
    public void setCrew(int i, Upgrade u)
    {
        crewMembers[i] = u;
    }
    public void setActivatable(int i, Upgrade u)
    {
        activeUpgrades[i] = u;
    }

    public void useUpgrades()
    {
        speed = startingSpeed[ID] * starValue;
        shielding = startingShielding[ID] * starValue;
        reliability = startingReliability[ID] * starValue;
        storage = startingStorage[ID] * starValue;
        cleanliness = startingCleanliness[ID] * starValue;
        foreach(Upgrade nonActiveUpgrade in nonActiveUpgrades)
        {
            if (nonActiveUpgrade != null)
            {
                nonActiveUpgrade.doThing(this);
            }
        }
        foreach(Upgrade human in crewMembers)
        {
            if(human != null)
            {
                human.doThing(this);
            }
        }
        foreach(Upgrade activeUpgrade in activeUpgrades)
        {
            if (activeUpgrade != null && activeUpgrade.isActive)
            {
                activeUpgrade.doThing(this);
            }
        }
        if (zeroSpeed)
        {
            speed = 0;
        }
    }

    public void decreaseStarVal()
    {
        dStarvalue = (dStarvalue - 0.33);
        dStarvalue = dStarvalue + (0.33 * (reliability / 500.0));
        int tempStarvalue = starValue;
        starValue = (int)dStarvalue;
        if(starValue < 1)
        {
            starValue = 1;
        }
        if (starValue != tempStarvalue)
        {
            value = value - startingValues[ID];
            speed = startingSpeed[ID] * starValue;
            shielding = startingShielding[ID] * starValue;
            reliability = startingReliability[ID] * starValue;
            storage = startingStorage[ID] * starValue;
            cleanliness = startingCleanliness[ID] * starValue;
        }
    }

    public string doFailure()
    {
        string s = "";
        foreach (Upgrade u in nonActiveUpgrades)
        {
            if (u != null)
            {
                float x = Random.Range(1, 100);
                if (x > u.getStarVal() * 20.0f)
                {
                    u.isBroken = true;
                    s = s + u.getName().ToUpper() + " FAILURE" + "\n" + "\n";
                }
            }
        }
        foreach (Upgrade u in activeUpgrades)
        {
            if(u != null)
            {
                float x = Random.Range(1, 100);
                if (x > u.getStarVal() * 20.0f)
                {
                    u.isBroken = true;
                    s = s + u.getName().ToUpper() + " FAILURE" + "\n" + "\n";
                }
            }
        }
        return s;
    }

    public void unFailure()
    {
        foreach(Upgrade u in nonActiveUpgrades)
        {
            if(u != null)
            {
                u.isBroken = false;
            }
        }
        foreach(Upgrade u in activeUpgrades)
        {
            if(u != null)
            {
                u.isBroken = false;
            }
        }
    }
}
