using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShipMenuManager : MonoBehaviour
{
    // Start is called before the first frame update
    int page = 1;
    int page2 = 1;
    GameObject up1, up2, up3, up4, up5;
    GameObject[] ups = new GameObject[5];
    GameObject[] upButtons = new GameObject[10];
    void Start()
    {
        up1 = GameObject.Find("UpgradeThing1");
        up2 = GameObject.Find("UpgradeThing2");
        up3 = GameObject.Find("UpgradeThing3");
        up4 = GameObject.Find("UpgradeThing4");
        up5 = GameObject.Find("UpgradeThing5");
        ups[0] = up1;
        ups[1] = up2;
        ups[2] = up3;
        ups[3] = up4;
        ups[4] = up5;
        upButtons[0] = GameObject.Find("UpSellButton1");
        upButtons[1] = GameObject.Find("UpUpButton1");
        upButtons[2] = GameObject.Find("UpSellButton2");
        upButtons[3] = GameObject.Find("UpUpButton2");
        upButtons[4] = GameObject.Find("UpSellButton3");
        upButtons[5] = GameObject.Find("UpUpButton3");
        upButtons[6] = GameObject.Find("UpSellButton4");
        upButtons[7] = GameObject.Find("UpUpButton4");
        upButtons[8] = GameObject.Find("UpSellButton5");
        upButtons[9] = GameObject.Find("UpUpButton5");
        foreach(GameObject up in ups)
        {
            up.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.Find("shipStuff")!=null)
        {
            GameObject.Find("NumeratorShip").GetComponentInChildren<Text>().text = (page)+"";
            GameObject.Find("DenominatorShip").GetComponentInChildren<Text>().text = (((int)InventoryManager.numShips()-1) / 6 + 1) + "";
            GameObject.Find("NumeratorUpgrade").GetComponentInChildren<Text>().text = (page2) + "";
            GameObject.Find("DenominatorUpgrade").GetComponentInChildren<Text>().text = (((int)InventoryManager.numUpgrades()-1) / 5 + 1) + "";
            displayUpgrades();
        }
    }
    public void shipPageUpdate(int x)
    {
        page = (page + x);
        if(page > (int)InventoryManager.numShips() / 6 + 1)
        {
            page = 1;
        }
        else if (page < 1)
        {
            page = (int)InventoryManager.numShips() / 6 + 1;
        }

    }
    public void upgradePageUpdate(int x)
    {
        page2 = page2 + x;
        if (page2 > (int)InventoryManager.numUpgrades() / 5 + 1)
        {
            page2 = 1;
        }
        else if(page2 < 1)
        {
            page2 = (int)InventoryManager.numUpgrades() / 5 + 1;
        }
    }

    void displayUpgrades()
    {
        
        foreach (GameObject up in ups)
        {
            up.SetActive(false);
        }

        if (page2 >= ((int)InventoryManager.numUpgrades()-1) / 5 + 1)
        {
            for (int i = 0; i <= (((int)InventoryManager.numUpgrades() - 1) % 5); i++)
            {
                ups[i].SetActive(true);
                upButtons[i * 2].SetActive(true);
                upButtons[i * 2 + 1].SetActive(true);
                Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + i);
                ups[i].GetComponent<SpriteRenderer>().sprite = u.getSprite();
                int x = i + 1;
                if (u.isHuman)
                {
                    GameObject.Find("SellUp"+x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Fire");
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Train");
                }
                else
                {
                    GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Sell"); ;
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Upgrade"); ;
                }
                if (u.getStarVal() == 5)
                {
                    GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "N/A";
                }
                else
                {
                    GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "$" + u.getValue() * 2;
                }
                GameObject.Find("SellPrice" + x).GetComponent<Text>().text = "$" + u.getValue();
                for(int k=1; k<=5; k++)
                {
                    GameObject star = GameObject.Find(x + "upstar" + k);
                    if(k <= u.getStarVal())
                    {
                        star.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("fullstar");
                    }
                    else
                    {
                        star.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                    }
                }
            }
            for(int i=((int)InventoryManager.numUpgrades()); i< ups.Length; i++)
            {
                ups[i].SetActive(false);
                upButtons[i * 2].SetActive(false);
                upButtons[i * 2 + 1].SetActive(false);
                GameObject.Find("UpgradePrice" + (i+1)).GetComponent<Text>().text = "";
                GameObject.Find("SellPrice" + (i+1)).GetComponent<Text>().text = "";
            }
        }

        else
        {
            for(int i=0; i <= 4; i++)
            {
                ups[i].SetActive(true);
                upButtons[i * 2].SetActive(true);
                upButtons[i * 2 + 1].SetActive(true);
                Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + i);
                ups[i].GetComponent<SpriteRenderer>().sprite = u.getSprite();
                int x = i + 1;
                if (u.isHuman)
                {
                    GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Fire");
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Train");
                }
                else
                {
                    GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Sell"); ;
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Upgrade"); ;
                }
                if (u.getStarVal() == 5)
                {
                    GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "N/A";
                }
                else
                {
                    GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "$" + u.getValue() * 2;
                }
                GameObject.Find("SellPrice" + x).GetComponent<Text>().text = "$" + u.getValue();
                for (int k = 1; k <= 5; k++)
                {
                    GameObject star = GameObject.Find(x + "upstar" + k);
                    if (k <= u.getStarVal())
                    {
                        star.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("fullstar");
                    }
                    else
                    {
                        star.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                    }
                }
            }
        }

    }
    public void UpgradeU(int k)
    {
        int i = k - 1;
        Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + i);
        u.makeBetter();
    }
    public void SellU(int k)
    {
        int i = k - 1;
        Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + i);
        WealthManager.addWealth(u.getValue());
        if (u.isHuman)
        {
            WealthManager.addLoss(-u.getValue());
        }
        InventoryManager.removeUpgrade((page2 - 1) * 5 + i);
    }
}

