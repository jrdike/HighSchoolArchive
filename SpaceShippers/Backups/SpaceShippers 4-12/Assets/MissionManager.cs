using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionManager
{
    bool active = false;
    Ship s;
    int difficulty;
    double time;
    long profit;
    long loss;
    GameObject timer = null;
    public MissionManager(Ship s, int difficulty, double time, long profit, long loss)
    {
        active = true;
        this.s = s;
        this.difficulty = difficulty;
        this.time = time;
        this.profit = profit;
        this.loss = loss;
    }

    public void terminate()
    {
        active = false;
    }

    public void updateTime(double time)
    {
        this.time = time;
    }

    public void displayTime()
    {
        int intTime = (int)(time + 1);
        int evenIntTime = intTime - intTime % 60;
        int min = evenIntTime / 60;
        int sec = intTime % 60;
        if(GameObject.Find("Timer") != null)
        {
            timer = GameObject.Find("Timer");
            if(sec < 10)
            {
                timer.GetComponentInChildren<Text>().text = min + ":0" + sec;
            }
            else
            {
                timer.GetComponentInChildren<Text>().text = min + ":" + sec;
            }
        }
        else
        {
            timer = null;
        }
    }

    public double getTime()
    {
        return time;
    }

    public long getProfit()
    {
        return profit;
    }
    public void removeProfit()
    {
        profit = profit/2 - (profit / 2) % 10;
    }
    public long getLoss()
    {
        return loss;
    }

    public Ship getShip()
    {
        return s;
    }

    public int getDifficulty()
    {
        return difficulty;
    }

}
