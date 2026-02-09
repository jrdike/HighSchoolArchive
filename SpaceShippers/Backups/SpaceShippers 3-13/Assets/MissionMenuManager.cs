
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionMenuManager : MonoBehaviour
{
    // Start is called before the first frame update
    static long startWealth;
    static string[] missionDiffs = new string[3];
    static string[] missionTimes = new string[3];
    static long[] missionProfits = new long[3];
    static long[] initialProfits = new long[3];
    static long[] missionLosses = new long[3];

    static int[] actualDifficulties = new int[3];
    static double[] actualTimes = new double[3];
    void Start()
    {
        startWealth = WealthManager.getWealth();
        if (startWealth < 50000 && startWealth > -50000)
        {
            startWealth = 50000;
        }
        for (int i = 1; i <= 3; i++)
        {
            double diff = Random.Range(0, 100);
            string difficulty = "";
            int actualDiff = 0;
            if (diff < 34)
            {
                difficulty = "Easy";
                actualDiff = 1;
            }
            else if (diff < 68)
            {
                difficulty = "Normal";
                actualDiff = 2;
            }
            else
            {
                difficulty = "Hard";
                actualDiff = 3;
            }
            missionDiffs[i - 1] = difficulty;
            actualDifficulties[i - 1] = actualDiff;
            double timeRand = Random.Range(0, 600);
            string time = "";
            double actualTime = 0;
            if(timeRand < 100)
            {
                time = "0:30";
                actualTime = 30;
            }
            else if(timeRand < 200)
            {
                time = "1:00";
                actualTime = 60;
            }
            else if(timeRand < 300)
            {
                time = "1:30";
                actualTime = 90;
            }
            else if(timeRand < 400)
            {
                time = "2:00";
                actualTime = 120;
            }
            else if(timeRand < 500)
            {
                time = "2:30";
                actualTime = 150;
            }
            else
            {
                time = "3:00";
                actualTime = 180;
            }
            missionTimes[i - 1] = time;
            actualTimes[i - 1] = actualTime;
            GameObject.Find("Mission" + i + "Difficulty").GetComponentInChildren<Text>().text = difficulty;
            GameObject.Find("Mission" + i + "Time").GetComponentInChildren<Text>().text = time;

            long profit = (long)((System.Math.Abs(startWealth) * 0.3 * Random.Range(0.1f, 1) *  actualDiff) * (actualTime/90));
            profit = ((profit - profit % 10) / 50);
            initialProfits[i - 1] = profit;
            if (InventoryManager.getActiveShip() != null)
            {
                profit = profit * InventoryManager.getActiveShip().getStorage();
            }
            long loss = (long)((System.Math.Abs(startWealth) * 0.3 * Random.Range(0.1f, 1) *  actualDiff) * (actualTime/90));
            loss = (loss - loss % 10);
            missionProfits[i - 1] = profit;
            missionLosses[i - 1] = loss;
            GameObject.Find("Mission" + i + "Profit").GetComponentInChildren<Text>().text = "$" + profit;
            GameObject.Find("Mission" + i + "Loss").GetComponentInChildren<Text>().text = "$" + loss;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.Find("missionStuff") != null)
        {
            for (int i = 0; i <= 2; i++)
            {
                if(InventoryManager.getActiveShip() != null)
                {
                    missionProfits[i] = initialProfits[i] * InventoryManager.getActiveShip().getStorage();
                }
                else
                {
                    missionProfits[i] = initialProfits[i];
                }
                GameObject.Find("Mission" + (i + 1) + "Difficulty").GetComponentInChildren<Text>().text = missionDiffs[i];
                GameObject.Find("Mission" + (i + 1) + "Time").GetComponentInChildren<Text>().text = missionTimes[i];
                GameObject.Find("Mission" + (i + 1) + "Profit").GetComponentInChildren<Text>().text = "$" + missionProfits[i];
                GameObject.Find("Mission" + (i + 1) + "Loss").GetComponentInChildren<Text>().text = "$" + (missionLosses[i]+WealthManager.getLoss());
                
            }
        }

    }

    public static void regenerateMissions()
    {
        startWealth = WealthManager.getWealth();
        if(startWealth < 50000)
        {
            startWealth = 50000;
        }
        for (int i = 1; i <= 3; i++)
        {
            double diff = Random.Range(0, 100);
            string difficulty = "";
            int actualDiff = 0;
            if (diff < 34)
            {
                difficulty = "Easy";
                actualDiff = 1;
            }
            else if (diff < 68)
            {
                difficulty = "Normal";
                actualDiff = 2;
            }
            else
            {
                difficulty = "Hard";
                actualDiff = 3;
            }
            missionDiffs[i - 1] = difficulty;
            actualDifficulties[i - 1] = actualDiff;
            double timeRand = Random.Range(0, 600);
            string time = "";
            double actualTime = 0;
            if (timeRand < 100)
            {
                time = "0:30";
                actualTime = 30;
            }
            else if (timeRand < 200)
            {
                time = "1:00";
                actualTime = 60;
            }
            else if (timeRand < 300)
            {
                time = "1:30";
                actualTime = 90;
            }
            else if (timeRand < 400)
            {
                time = "2:00";
                actualTime = 120;
            }
            else if (timeRand < 500)
            {
                time = "2:30";
                actualTime = 150;
            }
            else
            {
                time = "3:00";
                actualTime = 180;
            }
            missionTimes[i - 1] = time;
            actualTimes[i - 1] = actualTime;
            long profit = (long)((System.Math.Abs(startWealth) * 0.3 * Random.Range(0.1f, 1) * actualDiff)  * (actualTime/90));
            profit = (long)((profit - profit % 10) / 50);
            initialProfits[i - 1] = profit;
            if (InventoryManager.getActiveShip() != null)
            {
                profit = profit * InventoryManager.getActiveShip().getStorage();
            }
            long loss = (long)((System.Math.Abs(startWealth) * 0.3 * Random.Range(0.1f, 1) * actualDiff));
            loss = (loss - loss % 10);
            missionProfits[i - 1] = profit;
            missionLosses[i - 1] = loss;
        }
    }
    public void makeMission(int i)
    {
        long profit = missionProfits[i - 1];
        long loss = missionProfits[i - 1];
        int difficulty = actualDifficulties[i - 1];
        double startTime = actualTimes[i - 1];
        if(InventoryManager.getActiveShip() != null)
        {
            Ship s = InventoryManager.getActiveShip();
            MissionMaker.newMission(s, difficulty, startTime, profit, loss);
        }
    }
} 

