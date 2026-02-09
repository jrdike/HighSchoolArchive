using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade
{
    bool onShip;
    Ship attachedShip;
    public bool isActivatable;
    public bool isHuman;
    public bool isActive;
    int starValue;
    Sprite[] sprites = {Resources.Load<Sprite>("Upgrades/janitor"), Resources.Load<Sprite>("Upgrades/mechanic"),
    Resources.Load<Sprite>("Upgrades/programmer"), Resources.Load<Sprite>("Upgrades/captain"),
    Resources.Load<Sprite>("Upgrades/technician"), Resources.Load<Sprite>("Upgrades/repairman"),
    Resources.Load<Sprite>("Upgrades/itprofessional"), Resources.Load<Sprite>("Upgrades/shipmaster"),
    Resources.Load<Sprite>("Upgrades/specialist"), Resources.Load<Sprite>("Upgrades/externalshielding"),
    Resources.Load<Sprite>("Upgrades/cargobay"), Resources.Load<Sprite>("Upgrades/rocketthrusters"),
    Resources.Load<Sprite>("Upgrades/vacuumbot"), Resources.Load<Sprite>("Upgrades/antibreaksupply"),
    Resources.Load<Sprite>("Upgrades/energyefficientthruster"), Resources.Load<Sprite>("Upgrades/emergencyshield"),
    Resources.Load<Sprite>("Upgrades/extrabay"), Resources.Load<Sprite>("Upgrades/storagetank"),
    Resources.Load<Sprite>("Upgrades/durableshielding"), Resources.Load<Sprite>("Upgrades/hyperspeedengines"),
    Resources.Load<Sprite>("Upgrades/spikeshield"), Resources.Load<Sprite>("Upgrades/jettisondoor"),
    Resources.Load<Sprite>("Upgrades/timedilator"), Resources.Load<Sprite>("Upgrades/forcefield"),
    Resources.Load<Sprite>("Upgrades/ultradrive"), Resources.Load<Sprite>("Upgrades/ultratimedilator"),
    Resources.Load<Sprite>("Upgrades/deflectorwave"), Resources.Load<Sprite>("Upgrades/lightwave"),
    Resources.Load<Sprite>("Upgrades/warpdrive")};
    Sprite sprite;
    int[] startingValues = {1000, 1000, 2000, 2000, 2000, 3000, 4000, 5000, 8000, 1000, 2000, 2000, 1500, 1500, 3500,
    3000, 4000, 4000, 5000, 10000, 2000, 1500, 5000, 3000, 3000, 10000, 8000, 10000, 10000, 25000};
    int startingValue;
    int value;
    string[] names = {"Janitor", "Mechanic", "Programmer", "Captain", "Technician", "Repairman", "IT Professional",
    "Shipmaster", "Specialist", "External Shields", "Cargo Bay", "Rocket Thrusters", "Vacuum Bot", "Anti-Break Supply",
    "Energy-Efficient Thrusters", "Emergency Shield", "Extra Bay", "Storage Tank", "Durable Shields", "Hyperspeed Engines",
    "Spike Shield", "Jettison Door", "Time Dilator", "Force Field", "Ultra-Drive", "Ultra Time Dilator", "Deflector Wave",
    "Invincibility Shield", "Lightwave", "Warp Drive"};
    string name;

    public Upgrade(int uID)
    {
        onShip = false;
        attachedShip = null;
        if(uID < 9)
        {
            isHuman = true;
            isActive = true;
            isActivatable = false;
        }
        else if(uID >= 20)
        {
            isHuman = false;
            isActive = false;
            isActivatable = true;
        }
        else{
            isHuman = false;
            isActive = true;
            isActivatable = false;
        }
        sprite = sprites[uID];
        startingValue = startingValues[uID];
        name = names[uID];

        double starDetermination = Random.Range(0, 101);
        if (starDetermination > 99)
        {
            starValue = 5;
        }
        else if (starDetermination > 85)
        {
            starValue = 4;
        }
        else if (starDetermination > 60)
        {
            starValue = 3;
        }
        else if (starDetermination > 20)
        {
            starValue = 2;
        }
        else
        {
            starValue = 1;
        }
        value = startingValue * starValue;

    }
    public void doThing()
    {
        if (isActive && onShip)
        {

        }
    }

    public int getStarVal()
    {
        return starValue;
    }
    public Sprite getSprite()
    {
        return sprite;
    }
    public int getValue()
    {
        return value;
    }
    public string getName()
    {
        return name;
    }

    public void makeBetter()
    {
        if(starValue < 5)
        {
            starValue++;
            if (isHuman)
            {
                WealthManager.addLoss(startingValue);
            }
            WealthManager.addWealth(-2 * value);
            value = value + startingValue;
        }
    }
}
