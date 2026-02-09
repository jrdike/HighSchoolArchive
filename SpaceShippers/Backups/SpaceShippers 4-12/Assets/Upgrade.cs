using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade
{
    int id;
    Ship attachedShip = null;
    bool onShip;
    public bool isActivatable;
    public bool isHuman;
    public bool isActive;
    public bool isBroken;
    int starValue;
    double dStarvalue;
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
    Resources.Load<Sprite>("Upgrades/invincibilityshield"), Resources.Load<Sprite>("Upgrades/lightwave"),
    Resources.Load<Sprite>("Upgrades/warpdrive")};
    Sprite sprite;
    int[] startingValues = {1000, 1000, 2000, 2000, 2000, 3000, 4000, 5000, 8000, 1000, 2000, 2000, 1500, 1500, 3500,
    3000, 4000, 4000, 5000, 10000, 2000, 1500, 5000, 3000, 3000, 10000, 10000, 10000, 25000};
    int startingValue;
    int value;
    string[] names = {"Janitor", "Mechanic", "Programmer", "Captain", "Technician", "Repairman", "IT Professional",
    "Shipmaster", "Specialist", "External Shields", "Cargo Bay", "Rocket Thrusters", "Vacuum Bot", "Anti-Break Supply",
    "Energy-Efficient Thrusters", "Emergency Shield", "Extra Bay", "Storage Tank", "Durable Shields", "Hyperspeed Engines",
    "Spike Shield", "Jettison Door", "Time Dilator", "Force Field", "Ultra-Drive", "Ultra Time Dilator", 
    "Invincibility Shield", "Lightwave", "Warp Drive"};
    string name;
    long loss = 0;
    public float activatability = 100;

    public Upgrade(int uID)
    {
        isBroken = false;
        onShip = false;
        id = uID;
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
        dStarvalue = starValue + 0.99;
        value = startingValue * starValue;
        if (isHuman)
        {
            loss = startingValue * starValue;
        }

    }
    public void doThing(Ship s)
    {
        if (!isBroken && isActive)
        {
            if (id == 0)
            {
                increaseCleanliness(s, 20 * getStarVal());
            }
            else if (id == 1)
            {
                increaseReliability(s, 20 * getStarVal());
            }
            else if (id == 2)
            {
                increaseShielding(s, 20 * getStarVal());
            }
            else if (id == 3)
            {
                increaseSpeed(s, 20 * getStarVal());
            }
            else if (id == 4)
            {
                increaseReliability(s, 40 * getStarVal());
            }
            else if (id == 5)
            {
                if (MissionOperator.m != null)
                {
                    if(MissionOperator.tempShielding < MissionOperator.m.getShip().getShielding())
                    {
                        MissionOperator.tempShielding = MissionOperator.tempShielding + 0.025f;
                    }
                }
            }
            else if (id == 6)
            {
                increaseReliability(s, 40 * getStarVal());
                increaseShielding(s, 20 * getStarVal());
            }
            else if (id == 7)
            {
                increaseSpeed(s, 30 * getStarVal());
                increaseStorage(s, 30 * getStarVal());
                increaseShielding(s, 30 * getStarVal());
                increaseCleanliness(s, 30 * getStarVal());
            }
            else if (id == 8)
            {
                if (MissionOperator.m != null)
                {
                    if (MissionOperator.tempShielding < MissionOperator.m.getShip().getShielding())
                    {
                        MissionOperator.tempShielding = MissionOperator.tempShielding + 0.025f;
                    }
                    for(int i=0; i<s.activeUpgrades.Length; i++)
                    {
                        if(s.activeUpgrades[i] != null)
                        {
                            if(s.activeUpgrades[i].activatability < 100)
                            {
                                s.activeUpgrades[i].activatability += 0.025f;
                            }
                        }
                    }
                }
            }
            else if (id == 9)
            {
                increaseShielding(s, 20 * getStarVal());
            }
            else if (id == 10)
            {
                increaseStorage(s, 20 * getStarVal());
                increaseSpeed(s, -10 * (6 - getStarVal()));
            }
            else if (id == 11)
            {
                increaseSpeed(s, 20 * getStarVal());
                increaseReliability(s, -10 * (6 - getStarVal()));
            }
            else if (id == 12)
            {
                increaseCleanliness(s, 20 * getStarVal());
            }
            else if (id == 13)
            {
                increaseReliability(s, 20 * getStarVal());
                increaseCleanliness(s, -10 * (6 - getStarVal()));
            }
            else if (id == 14)
            {
                increaseSpeed(s, 25 * getStarVal());
            }
            else if (id == 15)
            {
                if(MissionOperator.m != null)
                {
                    if(MissionOperator.tempShielding < 5)
                    {
                        MissionOperator.tempShielding = MissionOperator.m.getShip().getShielding() / 4f;
                        isActive = false;
                    }
                }
            }
            else if (id == 16)
            {
                increaseSpeed(s, 20 * getStarVal());
                increaseShielding(s, 20 * getStarVal());
                increaseStorage(s, 20 * getStarVal());
                increaseReliability(s, -15 * (6 - getStarVal()));
            }
            else if (id == 17)
            {
                increaseStorage(s, 40 * getStarVal());
                increaseReliability(s, 20 * (6 - getStarVal()));
            }
            else if (id == 18)
            {
                increaseShielding(s, 50 * getStarVal());
            }
            else if (id == 19)
            {
                increaseSpeed(s, 50 * getStarVal());
            }
            else if (id == 20)
            {
                Damage.activateSpikeShield(getStarVal()*5);
                activatability = 0;
                isActive = false;
            }
            else if (id == 21)
            {
                if (MissionOperator.m != null && activatability == 100)
                {
                    MissionOperator.m.removeProfit();
                    activatability = 0;
                }
                else if (MissionOperator.m != null)
                {
                    increaseSpeed(s, s.getSpeed() * getStarVal()/ 5);
                }
                else
                {
                    isActive = false;
                    activatability = 100;
                }
                
            }
            else if (id == 22)
            {
                if (activatability == 100)
                {
                    MissionOperator.timeConstant = 0.2f * 5f / getStarVal();
                    activatability = activatability - Time.deltaTime * 20;
                }
                else if (activatability < 0)
                {
                    activatability = 0;
                    MissionOperator.timeConstant = 1;
                    isActive = false;
                }
                else
                {
                    activatability = activatability - Time.deltaTime * 20;
                }
            }
            else if (id == 23)
            {
                MissionOperator.tempShielding = (1 + 0.2f * getStarVal()) * MissionOperator.tempShielding;
                if(MissionOperator.tempShielding > s.getShielding())
                {
                    MissionOperator.tempShielding = s.getShielding();
                }
                activatability = 0;
                isActive = false;
            }
            else if (id == 24)
            {
                if (activatability == 100)
                {
                    increaseSpeed(s, 100 * getStarVal());
                    activatability = activatability - Time.deltaTime * 20;
                }
                else if (activatability < 0)
                {
                    activatability = 0;
                    isActive = false;
                }
                else
                {
                    increaseSpeed(s, 100 * getStarVal());
                    activatability = activatability - Time.deltaTime * 20;
                }
            }
            else if (id == 25)
            {
                if (activatability == 100)
                {
                    MissionOperator.timeConstant = 0.0625f * 5f / getStarVal();
                    activatability = activatability - Time.deltaTime * 20;
                }
                else if (activatability < 0)
                {
                    activatability = 0;
                    MissionOperator.timeConstant = 1;
                    isActive = false;
                }
                else
                {
                    activatability = activatability - Time.deltaTime * 20;
                }
            }
            else if (id == 26)
            {
                if (activatability == 100)
                {
                    MissionOperator.damageConstant = 0;
                    activatability = activatability - Time.deltaTime * 20;
                }
                else if (activatability < 0)
                {
                    activatability = 0;
                    MissionOperator.damageConstant = 1;
                    isActive = false;
                }
                else
                {
                    activatability = activatability - Time.deltaTime * 20;
                }
            }
            else if (id == 27)
            {
                if (activatability == 100)
                {
                    MissionOperator.timeConstant = 0;
                    activatability = activatability - Time.deltaTime * 20;
                }
                else if (activatability < 0)
                {
                    activatability = 0;
                    MissionOperator.timeConstant = 1;
                    isActive = false;
                }
                else
                {
                    activatability = activatability - Time.deltaTime * 20;
                }
            }
            else if (id == 28)
            {
                if (activatability == 100)
                {
                    s.zeroSpeed = true;
                    activatability = activatability - Time.deltaTime * 20;
                    MissionOperator.tempShielding = MissionOperator.tempShielding - ((6 - getStarVal()) * MissionOperator.tempShielding / 300f);
                }
                else if (activatability < 0)
                {
                    s.zeroSpeed = false;
                    activatability = 0;
                    MissionOperator.time = -1;
                    isActive = false;
                }
                else
                {
                    activatability = activatability - Time.deltaTime * 20;
                    MissionOperator.tempShielding = MissionOperator.tempShielding - ((6 - getStarVal()) * MissionOperator.tempShielding / 300f);
                }
            }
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
        if(starValue < 5 && WealthManager.getWealth() - 2*value >= 0)
        {
            starValue++;
            dStarvalue = starValue + 0.99;
            if (isHuman)
            {
                loss = loss + startingValue;
            }
            WealthManager.addWealth(-2 * value);
            value = value + startingValue;
        }
    }

    public void increaseSpeed(Ship s, int x)
    {
        s.addSpeed(x);
    }
    public void increaseShielding(Ship s, int x)
    {
        s.addShielding(x);
    }
    public void increaseReliability(Ship s, int x)
    {
        s.addReliability(x);
    }
    public void increaseStorage(Ship s, int x)
    {
        s.addStorage(x);
    }
    public void increaseCleanliness(Ship s, int x)
    {
        s.addCleanliness(x);
    }

    public void addToShip(Ship x)
    {
        this.attachedShip = x;
        this.onShip = true;
    }

    public void removeFromShip()
    {
        this.attachedShip = null;
        this.onShip = false;
    }

    public Ship getAttachedShip()
    {
        return attachedShip;
    }

    public bool isOnShip()
    {
        return onShip;
    }

    public void decreaseStarVal(double x)
    {
        dStarvalue = dStarvalue - x;
        int tempStarValue = starValue;
        starValue = (int)dStarvalue;
        if(starValue < 1)
        {
            starValue = 1;
        }
        if (starValue != tempStarValue)
        {
            value = value - startingValue;
            if (isHuman)
            {
                loss = loss - startingValue;
            }
        }
    }

    public long getLoss()
    {
        return loss;
    }
}
