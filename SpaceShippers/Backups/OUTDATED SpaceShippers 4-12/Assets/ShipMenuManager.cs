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
    bool[] upselected = { false, false, false, false, false };
    GameObject[] upButtons = new GameObject[10];
    GameObject[] ships = new GameObject[5];
    GameObject[] shipButtons = new GameObject[5];
    GameObject[] bars = new GameObject[5];
    int focusShip = 0;
    Ship focusedShip = null;
    GameObject x;
    GameObject y;
    GameObject line;
    GameObject[] upgradeBoxes = new GameObject[2];
    GameObject[] crewBoxes = new GameObject[3];
    GameObject[] activeBoxes = new GameObject[3];
    GameObject[] attachedUpgrades = new GameObject[2];
    GameObject[] attachedCrew = new GameObject[3];
    GameObject[] attachedActives = new GameObject[3];
    void Start()
    {
        x = GameObject.Find("MainShipDisplay");
        y = GameObject.Find("DisplayedStuff");
        line = GameObject.Find("displine");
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
        ships[0] = GameObject.Find("ShipThing1");
        ships[1] = GameObject.Find("ShipThing2");
        ships[2] = GameObject.Find("ShipThing3");
        ships[3] = GameObject.Find("ShipThing4");
        ships[4] = GameObject.Find("ShipThing5");
        shipButtons[0] = GameObject.Find("ShipShipButt1");
        shipButtons[1] = GameObject.Find("ShipShipButt2");
        shipButtons[2] = GameObject.Find("ShipShipButt3");
        shipButtons[3] = GameObject.Find("ShipShipButt4");
        shipButtons[4] = GameObject.Find("ShipShipButt5");
        bars[0] = GameObject.Find("SpeedBar");
        bars[1] = GameObject.Find("ShieldBar");
        bars[2] = GameObject.Find("ReliabilityBar");
        bars[3] = GameObject.Find("StorageBar");
        bars[4] = GameObject.Find("CleanlinessBar");
        upgradeBoxes[0] = GameObject.Find("Upgradebox1");
        upgradeBoxes[1] = GameObject.Find("Upgradebox2");
        crewBoxes[0] = GameObject.Find("Crewbox1");
        crewBoxes[1] = GameObject.Find("Crewbox2");
        crewBoxes[2] = GameObject.Find("Crewbox3");
        activeBoxes[0] = GameObject.Find("ActiveBox1");
        activeBoxes[1] = GameObject.Find("ActiveBox2");
        activeBoxes[2] = GameObject.Find("ActiveBox3");
        attachedUpgrades[0] = GameObject.Find("up1attached");
        attachedUpgrades[1] = GameObject.Find("up2attached");
        attachedCrew[0] = GameObject.Find("crew1attached");
        attachedCrew[1] = GameObject.Find("crew2attached");
        attachedCrew[2] = GameObject.Find("crew3attached");
        attachedActives[0] = GameObject.Find("act1attached");
        attachedActives[1] = GameObject.Find("act2attached");
        attachedActives[2] = GameObject.Find("act3attached");
        foreach (GameObject up in ups)
        {
            up.SetActive(false);
        }
        foreach (GameObject ship in ships)
        {
            ship.SetActive(false);
        }
        foreach(GameObject g in attachedUpgrades)
        {
            g.SetActive(false);
        }
        foreach (GameObject g in attachedCrew)
        {
            g.SetActive(false);
        }
        foreach (GameObject g in attachedActives)
        {
            g.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.Find("shipStuff")!=null)
        {
            GameObject.Find("NumeratorShip").GetComponentInChildren<Text>().text = (page)+"";
            GameObject.Find("DenominatorShip").GetComponentInChildren<Text>().text = (((int)InventoryManager.numShips()-1) / 5 + 1) + "";
            GameObject.Find("NumeratorUpgrade").GetComponentInChildren<Text>().text = (page2) + "";
            GameObject.Find("DenominatorUpgrade").GetComponentInChildren<Text>().text = (((int)InventoryManager.numUpgrades()-1) / 5 + 1) + "";
            if (InventoryManager.numShips() != 0)
            {
                focusedShip = InventoryManager.getShip(focusShip);
                InventoryManager.getActiveShip();
                if (InventoryManager.numShips() == 1)
                {
                    setActiveShip();
                }
                x.SetActive(true);
                y.SetActive(true);
                line.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/menulines/displine"+((focusShip%5)+1));
                displayFocusedShip();
            }
            else
            {
                focusShip = 0;
                line.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/menulines/displine");
                x.SetActive(false);
                y.SetActive(false);
                focusedShip = null;
            }
            for(int i=0; i<upselected.Length; i++)
            {
                if (upselected[i])
                {
                    Camera cam = Camera.main;
                    ups[i].transform.position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, (-cam.transform.position.z));
                    ups[i].transform.position = cam.ScreenToWorldPoint(ups[i].transform.position);
                    
                }
            }
            displayUpgrades();
            displayShips();
        }
    }
    public void shipPageUpdate(int x)
    {
        page = (page + x);
        if(page > ((int)InventoryManager.numShips()-1) / 5 + 1)
        {
            page = 1;
        }
        else if (page < 1)
        {
            page = ((int)InventoryManager.numShips()-1) / 5 + 1;
        }
        focusShip = (page-1) * 5;
    }
    public void upgradePageUpdate(int x)
    {
        page2 = page2 + x;
        if (page2 > ((int)InventoryManager.numUpgrades()-1) / 5 + 1)
        {
            page2 = 1;
        }
        else if(page2 < 1)
        {
            page2 = ((int)InventoryManager.numUpgrades()-1) / 5 + 1;
        }
    }

    void displayUpgrades()
    {
        
        foreach (GameObject up in ups)
        {
            up.SetActive(false);
        }

        if(page2 > ((int)InventoryManager.numUpgrades()-1)/5 + 1)
        {
            page2--;
        }
        else if (page2 == ((int)InventoryManager.numUpgrades()-1) / 5 + 1)
        {
            for (int i = 0; i <= (((int)InventoryManager.numUpgrades() - 1) % 5); i++)
            {
                ups[i].SetActive(true);
                upButtons[i * 2].SetActive(true);
                upButtons[i * 2 + 1].SetActive(true);
                Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + i);
                ups[i].GetComponent<SpriteRenderer>().sprite = u.getSprite();
                int x = i + 1;
                if (upselected[i]) { /*Do Nothing*/ }
                else if (u.isHuman)
                {
                    GameObject.Find("SellUp"+x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Fire");
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Train");
                }
                else
                {
                    GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Sell"); ;
                    GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Upgrade"); ;
                }
                if (!upselected[i])
                {
                    if (u.getStarVal() == 5)
                    {
                        GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "N/A";
                    }
                    else
                    {
                        GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "$" + u.getValue() * 2;
                    }
                    GameObject.Find("SellPrice" + x).GetComponent<Text>().text = "$" + u.getValue();
                }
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
            for(int i=(((int)InventoryManager.numUpgrades()-1 % 5) + 1); i< ups.Length; i++)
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
                    if(GameObject.Find("SellUp"+x) != null)
                    {
                        GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Fire");
                        GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Train");
                    }
                }
                else
                {
                    if(GameObject.Find("SellUp"+x) != null)
                    {
                        GameObject.Find("SellUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Sell");
                        GameObject.Find("UpgradeUp" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/Upgrade");
                    }
                    
                }
                if (u.getStarVal() == 5)
                {
                    if(GameObject.Find("UpgradePrice"+x) != null)
                    {
                        GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "N/A";
                    }
                }
                else
                {
                    if(GameObject.Find("UpgradePrice"+x) != null)
                    {
                        GameObject.Find("UpgradePrice" + x).GetComponent<Text>().text = "$" + u.getValue() * 2;
                    }
                }
                if (GameObject.Find("SellPrice" + x))
                {
                    GameObject.Find("SellPrice" + x).GetComponent<Text>().text = "$" + u.getValue();
                }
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
        InventoryManager.removeUpgrade((page2 - 1) * 5 + i);
        if(page2 > (InventoryManager.numUpgrades()-1) / 5 + 1)
        {
            page2--;
        }
    }

    void displayShips()
    {
        foreach (GameObject ship in ships)
        {
            ship.SetActive(false);
        }
        if(page >= ((int)InventoryManager.numShips() - 1) / 5 + 1)
        {
            for (int i = 0; i <= (((int)InventoryManager.numShips() - 1) % 5); i++)
            {
                ships[i].SetActive(true);
                shipButtons[i].SetActive(true);
                Ship s = InventoryManager.getShip((page - 1) * 5 + i);
                ships[i].GetComponent<SpriteRenderer>().sprite = s.getSprite();
            }
            for (int i = (((int)InventoryManager.numShips()-1) % 5 + 1); i < 5; i++)
            {
                ships[i].SetActive(false);
                shipButtons[i].SetActive(false);
            }
        }
        else
        {
            for(int i=0; i<=4; i++)
            {
                ships[i].SetActive(true);
                shipButtons[i].SetActive(true);
                Ship s = InventoryManager.getShip((page - 1) * 5 + i);
                ships[i].GetComponent<SpriteRenderer>().sprite = s.getSprite();
            }
        }
    }
    public void setFocusShip(int k)
    {
        focusShip = (page-1) * 5 + (k - 1);
    }

    void displayFocusedShip()
    {
        focusedShip.useUpgrades();
        for (int i=1; i<=focusedShip.getStarValue(); i++)
        {
            GameObject.Find("dispShipStar" + i).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("beegfullstar");
        }
        for(int i=focusedShip.getStarValue()+1; i<=5; i++)
        {
            GameObject.Find("dispShipStar" + i).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("beegemptystar");
        }
        GameObject.Find("SellPriceDS").GetComponent<Text>().text = "$" + focusedShip.getValue();
        if(focusedShip.getStarValue() < 5)
        {
            GameObject.Find("UpgradePriceDS").GetComponent<Text>().text = "$" + (focusedShip.getValue() * 2);
        }
        else
        {
            GameObject.Find("UpgradePriceDS").GetComponent<Text>().text = "N/A";
        }
        if (focusedShip.isActive())
        {
            GameObject.Find("ActiveShipButton").GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/active");
        }
        else
        {
            GameObject.Find("ActiveShipButton").GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("UI/inactive");
        }
        bars[0].transform.localScale = new Vector3(focusedShip.getSpeed() / 4, 1, 1);
        bars[1].transform.localScale = new Vector3(focusedShip.getShielding() / 4, 1, 1);
        bars[2].transform.localScale = new Vector3(focusedShip.getReliability() / 4, 1, 1);
        bars[3].transform.localScale = new Vector3(focusedShip.getStorage() / 4, 1, 1);
        bars[4].transform.localScale = new Vector3(focusedShip.getCleanliness() / 4, 1, 1);
        for(int i=0; i<focusedShip.getNumUpgrades(); i++)
        {
            upgradeBoxes[i].SetActive(true);
            GameObject g = attachedUpgrades[i];
            if (focusedShip.nonActiveUpgrades[i] != null)
            {
                Upgrade u = focusedShip.nonActiveUpgrades[i];
                g.SetActive(true);
                Sprite s = u.getSprite();
                g.GetComponent<SpriteRenderer>().sprite = s;
                for(int x=1; x<=5; x++)
                {
                    GameObject.Find("up" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
                for(int x=1; x<=u.getStarVal(); x++)
                {
                    GameObject.Find("up" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("fullstar");
                }
                for(int x=5; i>u.getStarVal(); x--)
                {
                    GameObject.Find("up" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
            }
            else
            {
                g.SetActive(false);
            }
        }
        for(int i= focusedShip.getNumUpgrades(); i<upgradeBoxes.Length; i++)
        {
            upgradeBoxes[i].SetActive(false);
        }
        for (int i = 0; i < focusedShip.getCrew(); i++)
        {
            crewBoxes[i].SetActive(true);
            GameObject g = attachedCrew[i];
            if (focusedShip.crewMembers[i] != null)
            {
                Upgrade u = focusedShip.crewMembers[i];
                g.SetActive(true);
                Sprite s = u.getSprite();
                g.GetComponent<SpriteRenderer>().sprite = s;
                for(int x=1; x<=5; x++)
                {
                    GameObject.Find("crew" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
                for (int x = 1; x <= u.getStarVal(); x++)
                {
                    GameObject.Find("crew" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("fullstar");
                }
                for (int x = 5; i > u.getStarVal(); x--)
                {
                    GameObject.Find("crew" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
            }
            else
            {
                g.SetActive(false);
            }
        }
        for (int i = focusedShip.getCrew(); i < crewBoxes.Length; i++)
        {
            crewBoxes[i].SetActive(false);
        }
        for (int i = 0; i < focusedShip.getActivatables(); i++)
        {
            activeBoxes[i].SetActive(true);
            GameObject g = attachedActives[i];
            if (focusedShip.activeUpgrades[i] != null)
            {
                Upgrade u = focusedShip.activeUpgrades[i];
                g.SetActive(true);
                Sprite s = u.getSprite();
                g.GetComponent<SpriteRenderer>().sprite = s;
                for(int x=1; x<=5; x++)
                {
                    GameObject.Find("act" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
                for (int x = 1; x <= u.getStarVal(); x++)
                {
                    GameObject.Find("act" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("fullstar");
                }
                for (int x = 5; i > u.getStarVal(); x--)
                {
                    GameObject.Find("act" + (i + 1) + "astar" + x).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("emptystar");
                }
            }
            else
            {
                g.SetActive(false);
            }
        }
        for (int i = focusedShip.getActivatables(); i < activeBoxes.Length; i++)
        {
            activeBoxes[i].SetActive(false);
        }


    }

    public void sellShip()
    {
        for(int x=1; x<=3; x++)
        {
            restoreActive(x);
            restoreCrew(x);
            restoreUpgrade(x);
        }
        WealthManager.addWealth(focusedShip.getValue());
        InventoryManager.removeShip(focusShip);
        if (page > (InventoryManager.numShips() - 1) / 5 + 1)
        {
            page--;
        }
        if(focusShip >= InventoryManager.numShips())
        {
            focusShip--;
        }
    }

    public void upgradeShip()
    {
        focusedShip.makeBetter();
    }

    public void setActiveShip()
    {
        InventoryManager.getActiveShip().setActive(false);
        focusedShip.setActive(true);
    }

    public void moveUpgrade(int x)
    {
        upselected[x - 1] = true;
    }

    public void stopMoveUpgrade(int x)
    {
        upselected[x - 1] = false;
        Upgrade u = InventoryManager.getUpgrade((page2 - 1) * 5 + x-1);
        int y = -1;
        if (u.isHuman)
        {
            bool b = true;
            for(int i=0; i < crewBoxes.Length; i++)
            {
                Vector2 v = new Vector2(crewBoxes[i].transform.position.x, crewBoxes[i].transform.position.y);
                if(crewBoxes[i].activeInHierarchy && ups[x - 1].GetComponent<BoxCollider2D>().OverlapPoint(v) && focusedShip.crewMembers[i]==null)
                {
                    b = false;
                    y = i;
                }
            }
            if (b)
            {
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
            else
            {
                focusedShip.setCrew(y, u);
                InventoryManager.getUpgrade((page2 - 1) * 5 + x - 1).addToShip(focusedShip);
                InventoryManager.removeUpgrade((page2 - 1) * 5 + x - 1);
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
        }
        else if (u.isActivatable)
        {
            bool b = true;
            for (int i = 0; i < activeBoxes.Length; i++)
            {
                Vector2 v = new Vector2(activeBoxes[i].transform.position.x, activeBoxes[i].transform.position.y);
                if (activeBoxes[i].activeInHierarchy && ups[x - 1].GetComponent<BoxCollider2D>().OverlapPoint(v) && focusedShip.activeUpgrades[i] == null)
                {
                    b = false;
                    y = i;
                }
            }
            if (b)
            {
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
            else
            {
                focusedShip.setActivatable(y, u);
                InventoryManager.getUpgrade((page2 - 1) * 5 + x - 1).addToShip(focusedShip);
                InventoryManager.removeUpgrade((page2 - 1) * 5 + x - 1);
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
        }
        else
        {
            bool b = true;
            for (int i = 0; i < upgradeBoxes.Length; i++)
            {
                Vector2 v = new Vector2(upgradeBoxes[i].transform.position.x, upgradeBoxes[i].transform.position.y);
                if (upgradeBoxes[i].activeInHierarchy && ups[x - 1].GetComponent<BoxCollider2D>().OverlapPoint(v) && focusedShip.nonActiveUpgrades[i] == null)
                {
                    b = false;
                    y = i;
                }
            }
            if (b)
            {
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
            else
            {
                focusedShip.setUpgrade(y, u);
                InventoryManager.getUpgrade((page2 - 1) * 5 + x - 1).addToShip(focusedShip);
                InventoryManager.removeUpgrade((page2 - 1) * 5 + x - 1);
                ups[x - 1].transform.position = new Vector3((float)(2.3 * 1.18), (float)((((x - 1) * -0.75) + 1) * 1.25));
            }
        }
    }

    public void restoreUpgrade(int x)
    {
        if (focusedShip != null)
        {
            if ((x-1) < focusedShip.nonActiveUpgrades.Length)
            {
                if (focusedShip.nonActiveUpgrades[x - 1] != null)
                {
                    focusedShip.nonActiveUpgrades[x - 1].removeFromShip();
                    InventoryManager.addUpgrade(focusedShip.nonActiveUpgrades[x - 1]);
                    focusedShip.nonActiveUpgrades[x - 1] = null;
                }
            }
        }
    }
    public void restoreCrew(int x)
    {
        if(focusedShip != null)
        {
            if((x-1) < focusedShip.crewMembers.Length)
            {
                if (focusedShip.crewMembers[x - 1] != null)
                {
                    focusedShip.crewMembers[x - 1].removeFromShip();
                    InventoryManager.addUpgrade(focusedShip.crewMembers[x - 1]);
                    focusedShip.crewMembers[x - 1] = null;
                }
            }
        }
    }
    public void restoreActive(int x)
    {
        if(focusedShip != null)
        {
            if ((x-1) < focusedShip.activeUpgrades.Length)
            {
                if (focusedShip.activeUpgrades[x - 1] != null)
                {
                    focusedShip.activeUpgrades[x - 1].removeFromShip();
                    InventoryManager.addUpgrade(focusedShip.activeUpgrades[x - 1]);
                    focusedShip.activeUpgrades[x - 1] = null;
                }
            }
        }
    }
}

