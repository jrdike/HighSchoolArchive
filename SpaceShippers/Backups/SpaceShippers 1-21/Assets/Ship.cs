using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship
{
    int ID;
    int starValue;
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
    public Ship(int inID)
    {
        if(inID == 0)
        {
            name = "Old Reliable";
            sprite = Resources.Load<Sprite>("OlReliable");
        }
        else if(inID == 1)
        {
            name = "Speed Demon";
            sprite = Resources.Load<Sprite>("SpeedDemon");
        }
        else if(inID == 2)
        {
            name = "Space Truck";
            sprite = Resources.Load<Sprite>("SpaceTruck");
        }
        else if(inID == 3)
        {
            name = "Heavy Hitter";
            sprite = Resources.Load<Sprite>("HeavyHitter");
        }
        else if(inID == 4)
        {
            name = "Elite Transport Unit";
            sprite = Resources.Load<Sprite>("EliteTransportUnit");
        }
        else if(inID == 5)
        {
            name = "Heaven's Chariot";
            sprite = Resources.Load<Sprite>("HeavonsChariot");
        }
        else
        {
            name = "Old Reliable";
            sprite = Resources.Load<Sprite>("OlReliable.png");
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

        value = startingValues[ID] * starValue;
        speed = startingSpeed[ID] * starValue;
        shielding = startingShielding[ID] * starValue;
        reliability = startingReliability[ID] * starValue;
        storage = startingStorage[ID] * starValue;
        cleanliness = startingCleanliness[ID] * starValue;

        
    }
    public void setActive()
    {
        active = true;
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
}
