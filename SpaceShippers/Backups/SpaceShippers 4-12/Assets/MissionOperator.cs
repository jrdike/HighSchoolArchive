using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionOperator : MonoBehaviour
{
    // Start is called before the first frame update
    public static double time;
    public static MissionManager m = null;
    static long x = 0;
    static float speed = 0;
    static float xLeft = -2.9f;
    static float xRight = 8.6f;
    static float yTop = 4.6f;
    static float yBot = -4.6f;
    static Sprite shipSprite = null;
    public static Vector2 defaultPosition = new Vector2(3, 0.5f);
    static GameObject timer, successful, succbutton, failure, failbutton, GainText, LossText, NetText, player, shieldingBar, Failures;
    public static float tempShielding = 0;
    static GameObject upBox1, upBox2, upBox3;
    static GameObject up1, up2, up3;
    static GameObject upBar1, upBar2, upBar3;
    static GameObject[] upBoxes = new GameObject[3];
    static GameObject[] ups = new GameObject[3];
    static GameObject[] upBars = new GameObject[3];
    static GameObject upTelegraph, downTelegraph, leftTelegraph, rightTelegraph;
    public static GameObject[] telegraphs = new GameObject[4];
    static bool checkFail = false;
    static int i = 0;
    public static bool noPattern = false;
    public static float timeConstant = 1;
    public static float damageConstant = 1;
    GameObject[] boomerangs = new GameObject[4];
    void Start()
    {
        player = GameObject.Find("Player");
        player.SetActive(true);
        timer = GameObject.Find("Timer");
        timer.SetActive(true);
        successful = GameObject.Find("success");
        successful.SetActive(false);
        failure = GameObject.Find("failure");
        failure.SetActive(false);
        succbutton = GameObject.Find("succbutton");
        succbutton.SetActive(false);
        failbutton = GameObject.Find("failbutton");
        failbutton.SetActive(false);
        GainText = GameObject.Find("GainText");
        LossText = GameObject.Find("LossText");
        Failures = GameObject.Find("Failures");
        NetText = GameObject.Find("NetText");
        GainText.GetComponent<Text>().text = "";
        LossText.GetComponent<Text>().text = "";
        Failures.GetComponent<Text>().text = "";
        shieldingBar = GameObject.Find("ShieldBar");
        upBox1 = GameObject.Find("MissionUpBox1");
        upBox2 = GameObject.Find("MissionUpBox2");
        upBox3 = GameObject.Find("MissionUpBox3");
        up1 = GameObject.Find("MissionUp1");
        up2 = GameObject.Find("MissionUp2");
        up3 = GameObject.Find("MissionUp3");
        upBar1 = GameObject.Find("insidebox1");
        upBar2 = GameObject.Find("insidebox2");
        upBar3 = GameObject.Find("insidebox3");
        upBoxes[0] = upBox1;
        upBoxes[1] = upBox2;
        upBoxes[2] = upBox3;
        ups[0] = up1;
        ups[1] = up2;
        ups[2] = up3;
        upBars[0] = upBar1;
        upBars[1] = upBar2;
        upBars[2] = upBar3;
        upBox1.SetActive(false);
        upBox2.SetActive(false);
        upBox3.SetActive(false);
        upTelegraph = GameObject.Find("TopTelegraph");
        downTelegraph = GameObject.Find("BottomTelegraph");
        leftTelegraph = GameObject.Find("LeftTelegraph");
        rightTelegraph = GameObject.Find("RightTelegraph");
        telegraphs[3] = leftTelegraph;
        telegraphs[2] = rightTelegraph;
        telegraphs[0] = upTelegraph;
        telegraphs[1] = downTelegraph;
        upTelegraph.SetActive(false);
        downTelegraph.SetActive(false);
        leftTelegraph.SetActive(false);
        rightTelegraph.SetActive(false);
        for(int i=0; i<boomerangs.Length; i++)
        {
            boomerangs[i] = i == 0 ? GameObject.Find("Boomerang") : GameObject.Find("Boomerang" + i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (m != null)
        {
            KeyCode[] keycodes = { KeyCode.Z, KeyCode.X, KeyCode.C };
            for (int i = 0; i < m.getShip().activeUpgrades.Length; i++)
            {
                if (m.getShip().activeUpgrades[i] != null)
                {
                    if (Input.GetKeyDown(keycodes[i]) && m.getShip().activeUpgrades[i].activatability >= 100)
                    {
                        m.getShip().activeUpgrades[i].isActive = true;
                    }
                }
            }
        }

        double x = Time.deltaTime * timeConstant;
        time = time - x;
        if (time < 0)
        {
            time = 0;
        }
        if (m != null)
        {
            m.updateTime(time);
            m.displayTime();
            int k = 0;
            for (int i = 0; i < m.getShip().activeUpgrades.Length; i++)
            {
                upBoxes[i].SetActive(true);
                k++;
            }
            for (int i = k; i < upBoxes.Length; i++)
            {
                upBoxes[i].SetActive(false);
            }
            m.getShip().useUpgrades();
            GlobalValues.projectileSpeed = 3 * m.getDifficulty() * timeConstant;
            speed = (m.getShip().getSpeed() / GlobalValues.speedFactor);
        }

        if (time <= 0 && m != null)
        {
            EndMission(true);
        }

        movePlayer();
        if (m != null)
        {
            float xShield = ((float)tempShielding / (float)m.getShip().getShielding()) * 280;
            shieldingBar.transform.localScale = new Vector3(xShield, 2.2f, 1);
            for (int i = 0; i < upBars.Length; i++)
            {
                if (upBars[i] != null && i < m.getShip().activeUpgrades.Length)
                {
                    if (m.getShip().activeUpgrades[i] != null)
                    {
                        float y = (100.0f - m.getShip().activeUpgrades[i].activatability) * 0.01f;
                        upBars[i].transform.localScale = new Vector3(1, y, 1);
                    }
                }
            }
        }
        if (tempShielding < 0 && m != null)
        {
            EndMission(false);
        }

        if (checkFail && m != null)
        {
            string s = m.getShip().doFailure();
            Failures.GetComponent<Text>().text = s;
            for (int i = 0; i < m.getShip().activeUpgrades.Length; i++)
            {
                if (ups[i] != null)
                {
                    ups[i].GetComponent<SpriteRenderer>().sprite = m.getShip().activeUpgrades[i] != null ? m.getShip().activeUpgrades[i].getSprite() : Resources.Load<Sprite>("blank");
                }
            }
            for (int i = m.getShip().activeUpgrades.Length; i < ups.Length; i++)
            {
                if (ups[i] != null)
                {
                    ups[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("blank");
                }
            }
            checkFail = false;
        }

        if (time > GlobalValues.endingTime && noPattern && m != null && i < 5)
        {
            i++;
        }
        else if (time > GlobalValues.endingTime && noPattern && m != null)
        {
            noPattern = false;
            makePattern();

        }
        else
        {
            i = 0;
        }


        
    }

    public static void setManager(MissionManager mNew)
    {
        m = mNew;
        time = m.getTime();
        tempShielding = m.getShip().getShielding();
        shipSprite = m.getShip().getSprite();
        speed = (m.getShip().getSpeed() / GlobalValues.speedFactor);
        checkFailures();
        PlayerManager.reset(shipSprite);
        doPattern();
    }

    public void EndMission(bool success)
    {
        Failures.GetComponent<Text>().text = "";
        shieldingBar.SetActive(false);
        for(int i=0; i<m.getShip().nonActiveUpgrades.Length; i++)
        {
            if(m.getShip().nonActiveUpgrades[i] != null)
            {
                m.getShip().nonActiveUpgrades[i].isActive = true;
            }
        }
        for (int i = 0; i < m.getShip().activeUpgrades.Length; i++)
        {
            if (m.getShip().activeUpgrades[i] != null)
            {
                m.getShip().activeUpgrades[i].isActive = false;
                m.getShip().activeUpgrades[i].activatability = 100;
            }
        }
        foreach(GameObject boomerang in boomerangs)
        {
            boomerang.transform.localPosition = new Vector2(10, 10);
        }
        m.terminate();
        m.getShip().unFailure();
        for (int i = 0; i < upBoxes.Length; i++)
        {
            upBoxes[i].SetActive(false);
        }
        if (success)
        {
            x = m.getProfit();
            player.SetActive(false);
            timer.SetActive(false);
            m = null;
            successful.SetActive(true);
            successful.transform.position = new Vector3(-1, 0, 0);
            succbutton.SetActive(true);
            GainText.GetComponent<Text>().text = "$" + x;
            LossText.GetComponent<Text>().text = "$" + WealthManager.getLoss();
            long y = x - WealthManager.getLoss();
            NetText.GetComponent<Text>().text = y >= 0 ? "$" + y : "-$" + Mathf.Abs(y);
        }
        else
        {
            x = m.getLoss();
            player.SetActive(false);
            timer.SetActive(false);
            m = null;
            failure.SetActive(true);
            failure.transform.position = new Vector3(-1, 0, 0);
            failbutton.SetActive(true);
            GainText.GetComponent<Text>().text = "$0";
            LossText.GetComponent<Text>().text = "$" + (x + WealthManager.getLoss());
            NetText.GetComponent<Text>().text = "-$" + (x + WealthManager.getLoss());
        }
    }
    public void reload(bool b)
    {
        timer.SetActive(true);
        player.SetActive(true);
        shieldingBar.SetActive(true);
        shieldingBar.transform.localScale = new Vector3(0.1f, 2.2f, 1);
        GainText.GetComponent<Text>().text = "";
        LossText.GetComponent<Text>().text = "";
        NetText.GetComponent<Text>().text = "";
        Failures.GetComponent<Text>().text = "";
        if (b)
        {
            successful.transform.position = new Vector3(-25, 0, 0);
            successful.SetActive(false);
            WealthManager.addWealth(x - WealthManager.getLoss());
        }
        else
        {
            failure.transform.position = new Vector3(25, 0, 0);
            failure.SetActive(false);
            InventoryManager.removeActiveShip();
            WealthManager.addWealth(-x - WealthManager.getLoss());
        }
        for(int i=0; i<telegraphs.Length; i++)
        {
            if(telegraphs[i] != null)
            {
                telegraphs[i].SetActive(false);
            }
        }
        SceneManager.LoadScene("SampleScene");
        ClickScript.doRegenerate();
        TurnManager.addTurn();
        WealthManager.checkLoss();
    }

    public static void movePlayer()
    {
        if (player != null)
        {
            Vector2 position = player.transform.position;
            if (Input.GetKey(KeyCode.UpArrow))
            {
                float z = 1;
                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    z = 1 / Mathf.Sqrt(2);
                    position.x = Input.GetKey(KeyCode.RightArrow) ? position.x : position.x - (speed * z);
                    if (position.x < xLeft)
                    {
                        position.x = xLeft;
                    }
                }
                else if (Input.GetKey(KeyCode.RightArrow))
                {
                    z = 1 / Mathf.Sqrt(2);
                    position.x = Input.GetKey(KeyCode.LeftArrow) ? position.x : position.x + (speed * z);
                    if (position.x > xRight)
                    {
                        position.x = xRight;
                    }
                }
                position.y = Input.GetKey(KeyCode.DownArrow) ? position.y : position.y + (speed * z);
                if (position.y > yTop)
                {
                    position.y = yTop;
                }
            }
            else if (Input.GetKey(KeyCode.DownArrow))
            {
                float z = 1;
                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    z = 1 / Mathf.Sqrt(2);
                    position.x = Input.GetKey(KeyCode.RightArrow) ? position.x : position.x - (speed * z);
                    if (position.x < xLeft)
                    {
                        position.x = xLeft;
                    }
                }
                else if (Input.GetKey(KeyCode.RightArrow))
                {
                    z = 1 / Mathf.Sqrt(2);
                    position.x = Input.GetKey(KeyCode.LeftArrow) ? position.x : position.x + (speed * z);
                    if (position.x > xRight)
                    {
                        position.x = xRight;
                    }
                }
                position.y = Input.GetKey(KeyCode.UpArrow) ? position.y : position.y - (speed * z);
                if (position.y < yBot)
                {
                    position.y = yBot;
                }
            }
            else if (Input.GetKey(KeyCode.LeftArrow))
            {
                position.x = Input.GetKey(KeyCode.RightArrow) ? position.x : position.x - speed;
                if (position.x < xLeft)
                {
                    position.x = xLeft;
                }
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                position.x = Input.GetKey(KeyCode.LeftArrow) ? position.x : position.x + speed;
                if (position.x > xRight)
                {
                    position.x = xRight;
                }
            }
            player.transform.position = position;
        }
    }

    public static void checkFailures()
    {
        checkFail = true;
    }

    public static void damage()
    {
        if (!GlobalValues.damageDisabled)
        {
            tempShielding = tempShielding - (m.getDifficulty() / GlobalValues.damageFactor) * damageConstant;
            if(m.getDifficulty() == 6)
            {
                tempShielding = -1000 * damageConstant;
            }
        }
    }
    public static void doPattern()
    {
        noPattern = true;
    }

    public static void makePattern()
    {
        int z = 0;
        if (m.getDifficulty() == 1)
        {
            z = 9;
        }
        else if (m.getDifficulty() == 2)
        {
            z = 25;
        }
        else
        {
            z = 42;
        }
        

        float patternID = GlobalValues.forcedPattern;
        patternID = patternID < 0 || patternID > 42 ? Random.Range(0, z+1) : patternID;
        if (patternID <= 1)
        {
            SingleWaveSmallCircles.doIt = true;
        }
        else if(patternID <= 2)
        {
            DoubleWaveSmallCircles.doIt = true;
        }
        else if(patternID <= 3)
        {
            MediumCircle.doIt = true;
        }
        else if(patternID <= 4)
        {
            DoubleMediumCircle.doIt = true;
        }
        else if(patternID <= 5)
        {
            Explosive.doIt = true;
        }
        else if(patternID <= 6)
        {
            Sword.doIt = true;
        }
        else if(patternID <= 7)
        {
            StraightLaser.doIt = true;
        }
        else if(patternID <= 8)
        {
            SingleWaveMediumCircles.doIt = true;
        }
        else if(patternID <= 9)
        {
            CrossingSmallCircles.doIt = true;
        }
        else if(patternID <= 10)
        {
            BigCircle.doIt = true;
        }
        else if(patternID <= 11)
        {
            DoubleBigCircle.doIt = true;
        }
        else if(patternID <= 12)
        {
            Boomerang.doIt = true;
        }
        else if(patternID <= 13)
        {
            DoubleWaveMediumCircles.doIt = true;
        }
        else if(patternID <= 14)
        {
            TargetingLaser.doIt = true;
        }
        else if(patternID <= 15)
        {
            TripleStraightLaser.doIt = true;
        }
        else if(patternID <= 16)
        {
            WideStraightLaser.doIt = true;
        }
        else if(patternID <= 17)
        {
            InterlockingWaveSmallCircles.doIt = true;
        }
        else if(patternID <= 18)
        {
            DoubleExplosive.doIt = true;
        }
        else if(patternID <= 19)
        {
            RotatingLaser.doIt = true;
        }
        else if(patternID <= 20)
        {
            BouncingBall.doIt = true;
        }
        else if(patternID <= 21)
        {
            MediumExplosive.doIt = true;
        }
        else if(patternID <= 22)
        {
            CrossingMediumCircles.doIt = true;
        }
        else if(patternID <= 23)
        {
            SingleWaveBigCircles.doIt = true;
        }
        else if(patternID <= 24)
        {
            RandomSmallCircles.doIt = true;
        }
        else if(patternID <= 25)
        {
            DoubleSword.doIt = true;
        }
        else if(patternID <= 26)
        {
            DoubleRotatingLaser.doIt = true;
        }
        else if(patternID <= 27)
        {
            MultiBouncingBall.doIt = true;
        }
        else if(patternID <= 28)
        {
            BigBouncingBall.doIt = true;
        }
        else if(patternID <= 29)
        {
            XRotatingLaser.doIt = true;
        }
        else if(patternID <= 30)
        {
            InterlockingWaveMediumCircles.doIt = true;
        }
        else if(patternID <= 31)
        {
            TripleTargetingLaser.doIt = true;
        }
        else if(patternID <= 32)
        {
            MultiTargetingLaser.doIt = true;
        }
        else if(patternID <= 33)
        {
            TripleWideStraightLaser.doIt = true;
        }
        else if(patternID <= 34)
        {
            ExpandingLaser.doIt = true;
        }
        else if(patternID <= 35)
        {
            DoubleWaveBigCircles.doIt = true;
        }
        else if(patternID <= 36)
        {
            MultiExplosive.doIt = true;
        }
        else if(patternID <= 37)
        {
            UltraExplosive.doIt = true;
        }
        else if(patternID <= 38)
        {
            CrossingBigCircles.doIt = true;
        }
        else if(patternID <= 39)
        {
            LargeBoomerang.doIt = true;
        }
        else if(patternID <= 40)
        {
            MultiBoomerang.doIt = true;
        }
        else if(patternID <= 41)
        {
            RandomMediumCircles.doIt = true;
        }
        else
        {
            QuadrupleSword.doIt = true;
        }

    }
}
