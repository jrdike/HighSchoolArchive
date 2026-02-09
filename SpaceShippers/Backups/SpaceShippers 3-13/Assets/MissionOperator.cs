using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MissionOperator : MonoBehaviour
{
    // Start is called before the first frame update
    static double time;
    static MissionManager m = null;
    static long x = 0;
    static float speed = 0;
    static float xLeft = -2.9f;
    static float xRight = 8.6f;
    static float yTop = 4.6f;
    static float yBot = -4.6f;
    static Sprite shipSprite = null;
    public static Vector2 defaultPosition = new Vector2(3, 0.5f);
    static GameObject timer, successful, succbutton, failure, failbutton, GainText, LossText, NetText, player, shieldingBar, Failures;
    static int tempShielding = 0;
    static GameObject upBox1, upBox2, upBox3;
    static GameObject up1, up2, up3;
    static GameObject upBar1, upBar2, upBar3;
    static GameObject[] upBoxes = new GameObject[3];
    static GameObject[] ups = new GameObject[3];
    static GameObject[] upBars = new GameObject[3];
    static bool checkFail = false;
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
    }

    // Update is called once per frame
    void Update()
    {
        double x = Time.deltaTime;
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
        }

        if (time <= 0 && m != null)
        {
            EndMission(true);
        }

        movePlayer();
        if(m != null)
        {
            float xShield = ((float)tempShielding / (float)m.getShip().getShielding()) * 280;
            shieldingBar.transform.localScale = new Vector3(xShield, 2.2f, 1);
            for(int i=0; i<upBars.Length; i++)
            {
                if(upBars[i] != null && i < m.getShip().activeUpgrades.Length)
                {
                    if(m.getShip().activeUpgrades[i] != null)
                    {
                        float y = (100.0f - m.getShip().activeUpgrades[i].activatability) * 0.01f;
                        upBars[i].transform.localScale = new Vector3(1, y, 1);
                    }
                }
            }
        }
        if(tempShielding < 0 && m != null)
        {
            EndMission(false);
        }

        if(checkFail && m != null)
        {
            string s = m.getShip().doFailure();
            Failures.GetComponent<Text>().text = s;
            for(int i=0; i<m.getShip().activeUpgrades.Length; i++)
            {
                if(ups[i] != null)
                {
                    ups[i].GetComponent<SpriteRenderer>().sprite = m.getShip().activeUpgrades[i] != null ? m.getShip().activeUpgrades[i].getSprite() : Resources.Load<Sprite>("blank");
                }
            }
            for(int i=m.getShip().activeUpgrades.Length; i<ups.Length; i++)
            {
                if(ups[i] != null)
                {
                    ups[i].GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("blank");
                }
            }
            checkFail = false;
        }
    }

    public static void setManager(MissionManager mNew)
    {
        m = mNew;
        time = m.getTime();
        tempShielding = m.getShip().getShielding();
        shipSprite = m.getShip().getSprite();
        speed = (m.getShip().getSpeed() / 1000.0f);
        checkFailures();
        PlayerManager.reset(shipSprite);
    }

    public void EndMission(bool success)
    {
        Failures.GetComponent<Text>().text = "";
        shieldingBar.SetActive(false);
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
        GainText.GetComponent<Text>().text = "";
        LossText.GetComponent<Text>().text = "";
        NetText.GetComponent<Text>().text = "";
        Failures.GetComponent<Text>().text = "";
        if (b)
        {
            successful.SetActive(false);
            WealthManager.addWealth(x - WealthManager.getLoss());
        }
        else
        {
            failure.SetActive(false);
            InventoryManager.removeActiveShip();
            WealthManager.addWealth(-x - WealthManager.getLoss());
        }
        SceneManager.LoadScene("SampleScene");
        ClickScript.doRegenerate();
        TurnManager.addTurn();
        WealthManager.checkLoss();
    }

    public static void movePlayer()
    {
        if(player != null)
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
}
