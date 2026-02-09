using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    // Start is called before the first frame update
    static ArrayList shipShopInv = new ArrayList();
    static ArrayList upgradeShopInv = new ArrayList();
    static ArrayList disabledObjects = new ArrayList();
    static ArrayList disabledOrder = new ArrayList();
    static ArrayList disabledObjects2 = new ArrayList();
    static ArrayList disabledOrder2 = new ArrayList();
    void Start()
    {
        generateShips();
        generateUpgrades();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void generateShips()
    {
        shipShopInv = new ArrayList();
        for (int i = -1; i <= 1; i++)
        {
            int id = 0;
            double shipType = Random.Range(0, 2000);
            if(shipType > 1998)
            {
                id = 5;
            }
            else if(shipType > 1900)
            {
                id = 4;
            }
            else if(shipType > 1700)
            {
                id = 3;
            }
            else if(shipType > 1400)
            {
                id = 2;
            }
            else if(shipType > 800)
            {
                id = 1;
            }
            else
            {
                id = 0;
            }
            if(GlobalValues.forcedShip >=0 && GlobalValues.forcedShip <= 5)
            {
                id = GlobalValues.forcedShip;
            }
            Ship s = new Ship(id);
            shipShopInv.Add(s);
            int x = i + 2;
            GameObject g = new GameObject("shopship" + x);
            g.transform.parent = GameObject.Find("shopmenu").transform;
            g.transform.position = new Vector2((float)(i*4.72), (float)1);
            g.transform.localScale = new Vector2((float)0.3, (float)0.3);
            g.AddComponent<SpriteRenderer>();
            SpriteRenderer sr = g.GetComponent<SpriteRenderer>();
            sr.sprite = s.getSprite();
            sr.sortingOrder = 2;
            sr.sortingLayerName = "Display";

            int starVal = s.getStarValue();
            for(int j=1; j<=5; j++)
            {
                Sprite star;
                if(j <= starVal)
                {
                    star = Resources.Load<Sprite>("fullstar");
                }
                else
                {
                    star = Resources.Load<Sprite>("emptystar");
                }
                GameObject ratingStar = new GameObject(x + "star" + j);
                ratingStar.transform.parent = GameObject.Find("shopship" + x).transform;
                int k = j - 3;
                ratingStar.transform.position = new Vector2((float)(g.transform.position.x+(0.3 * k)), (float)(g.transform.position.y-0.6));
                ratingStar.transform.localScale = new Vector2((float)1.3, (float)1.3);
                ratingStar.AddComponent<SpriteRenderer>();
                SpriteRenderer starSR = ratingStar.GetComponent<SpriteRenderer>();
                starSR.sprite = star;
                starSR.sortingOrder = 2;
                starSR.sortingLayerName = "Display";
            }
            string sname = s.getName();
            int sprice = s.getValue();
            GameObject.Find("Ship"+x+"Name").GetComponentInChildren<Text>().text = sname;
            GameObject.Find("Ship" + x + "Price").GetComponentInChildren<Text>().text = "$" + sprice;
        }
        bool y = false;
        foreach(Ship s in shipShopInv){
            if(s.getValue() <= WealthManager.getWealth())
            {
                y = true;
            }
        }
        if (!y)
        {
            regenerateShips();
        }
    }
    public static void regenerateShips()
    {
        for (int x = 1; x <= 3; x++)
        {
            int id = 0;
            double shipType = Random.Range(0, 2000);
            if (shipType > 1998)
            {
                id = 5;
            }
            else if (shipType > 1900)
            {
                id = 4;
            }
            else if (shipType > 1700)
            {
                id = 3;
            }
            else if (shipType > 1400)
            {
                id = 2;
            }
            else if (shipType > 800)
            {
                id = 1;
            }
            else
            {
                id = 0;
            }
            if (GlobalValues.forcedShip >= 0 && GlobalValues.forcedShip <= 5)
            {
                id = GlobalValues.forcedShip;
            }
            Ship s = new Ship(id);
            shipShopInv[x - 1] = s;
            GameObject shopship = GameObject.Find("shopship" + x);
            if (shopship == null)
            {
                int multi = disabledOrder.IndexOf(x);
                disabledOrder.RemoveAt(multi);
                shopship = disabledObjects[0 + 4 * multi] as GameObject;
                shopship.SetActive(true);
                GameObject a = disabledObjects[1 + 4 * multi] as GameObject;
                GameObject b = disabledObjects[2 + 4 * multi] as GameObject;
                GameObject c = disabledObjects[3 + 4 * multi] as GameObject;
                a.SetActive(true);
                b.SetActive(true);
                c.SetActive(true);
                for (int i = 0; i <= 3; i++)
                {
                    disabledObjects.RemoveAt(4 * multi);
                }
            }
            else
            {
                shopship.SetActive(true);
                GameObject.Find("Ship" + x + "Name").SetActive(true);
                GameObject.Find("Ship" + x + "Price").SetActive(true);
                GameObject.Find("Ship" + x + "Button").SetActive(true);
            }
            SpriteRenderer sr = shopship.GetComponent<SpriteRenderer>();
            sr.sprite = s.getSprite();

            int starVal = s.getStarValue();
            for (int j = 1; j <= 5; j++)
            {
                Sprite star;
                if (j <= starVal)
                {
                    star = Resources.Load<Sprite>("fullstar");
                }
                else
                {
                    star = Resources.Load<Sprite>("emptystar");
                }
                GameObject ratingStar = GameObject.Find(x + "star" + j);

                SpriteRenderer starSR = ratingStar.GetComponent<SpriteRenderer>();
                starSR.sprite = star;

            }
            string sname = s.getName();
            int sprice = s.getValue();
            GameObject.Find("Ship" + x + "Name").GetComponentInChildren<Text>().text = sname;
            GameObject.Find("Ship" + x + "Price").GetComponentInChildren<Text>().text = "$" + sprice;
        }
        bool y = false;
        foreach (Ship s in shipShopInv)
        {
            if (s.getValue() <= WealthManager.getWealth())
            {
                y = true;
            }
        }
        if (!y && WealthManager.getWealth() >= 5000 && InventoryManager.numShips() == 0 && !(GlobalValues.refreshEnabled || GlobalValues.wealthAdding))
        {
            regenerateShips();
        }
        else if (!y && InventoryManager.numShips() == 0 && !(GlobalValues.refreshEnabled || GlobalValues.wealthAdding))
        {
            Ship s = new Ship(0);
            if(WealthManager.getWealth() > 0)
            {
                s.setValue(WealthManager.getWealth());
            }
            else
            {
                s.setValue(0);
            }
            s.setStarValue(1);
            shipShopInv[2] = s;
            GameObject shopship = GameObject.Find("shopship3");
            SpriteRenderer sr = shopship.GetComponent<SpriteRenderer>();
            sr.sprite = s.getSprite();

            int starVal = s.getStarValue();
            for (int j = 1; j <= 5; j++)
            {
                Sprite star;
                if (j <= starVal)
                {
                    star = Resources.Load<Sprite>("fullstar");
                }
                else
                {
                    star = Resources.Load<Sprite>("emptystar");
                }
                GameObject ratingStar = GameObject.Find("3star" + j);

                SpriteRenderer starSR = ratingStar.GetComponent<SpriteRenderer>();
                starSR.sprite = star;

            }
            string sname = s.getName();
            int sprice = s.getValue();
            GameObject.Find("Ship3Name").GetComponentInChildren<Text>().text = sname;
            GameObject.Find("Ship3Price").GetComponentInChildren<Text>().text = "$" + sprice;
        }
    }

    public static void purchaseShip(int x)
    {
        Ship s = shipShopInv[x] as Ship;
        if (!Input.GetKeyDown(KeyCode.Space) && (WealthManager.getWealth()-s.getValue() >= 0 || s.getValue()==0))
        {
            WealthManager.addWealth(-s.getValue());
            InventoryManager.addShip(s);
            shipShopInv.Remove(x);
            int k = x + 1;
            disabledObjects.Add(GameObject.Find("shopship" + k) as GameObject);
            GameObject.Find("shopship" + k).SetActive(false);
            disabledObjects.Add(GameObject.Find("Ship" + k + "Name") as GameObject);
            GameObject.Find("Ship" + k + "Name").SetActive(false);
            disabledObjects.Add(GameObject.Find("Ship" + k + "Price") as GameObject);
            GameObject.Find("Ship" + k + "Price").SetActive(false);
            disabledObjects.Add(GameObject.Find("Ship" + k + "Button") as GameObject);
            GameObject.Find("Ship" + k + "Button").SetActive(false);
            disabledOrder.Add(k);
        }
        
    }

    

    public static void generateUpgrades()
    {
        upgradeShopInv = new ArrayList();
        for(int i=-1; i<=1; i++)
        {
            Upgrade u = new Upgrade(newUpgradeID());
            upgradeShopInv.Add(u);
            int x = i + 2;
            GameObject g = new GameObject("shopupgrade" + x);
            g.transform.parent = GameObject.Find("shopmenu").transform;
            g.transform.position = new Vector2((float)(i * 4.72), (float)-1.8);
            g.AddComponent<SpriteRenderer>();
            SpriteRenderer sr = g.GetComponent<SpriteRenderer>();
            sr.sprite = u.getSprite();
            sr.sortingOrder = 2;
            sr.sortingLayerName = "Display";

            int starVal = u.getStarVal();
            for (int j = 1; j <= 5; j++)
            {
                Sprite star;
                if (j <= starVal)
                {
                    star = Resources.Load<Sprite>("fullstar");
                }
                else
                {
                    star = Resources.Load<Sprite>("emptystar");
                }
                GameObject ratingStar = new GameObject(x + "star" + j + "upgrade");
                ratingStar.transform.parent = GameObject.Find("shopupgrade" + x).transform;
                int k = j - 3;
                ratingStar.transform.position = new Vector2((float)(g.transform.position.x + (0.3 * k)), (float)(g.transform.position.y - 0.6));
                ratingStar.transform.localScale = new Vector2((float)0.5, (float)0.5);
                ratingStar.AddComponent<SpriteRenderer>();
                SpriteRenderer starSR = ratingStar.GetComponent<SpriteRenderer>();
                starSR.sprite = star;
                starSR.sortingOrder = 2;
                starSR.sortingLayerName = "Display";
            }
            string sname = u.getName();
            int sprice = u.getValue();
            string s = "$" + sprice;
            if (u.isHuman)
            {
                s = s + "/mission";
            }
            GameObject.Find("Upgrade" + x + "Name").GetComponentInChildren<Text>().text = sname;
            GameObject.Find("Upgrade" + x + "Price").GetComponentInChildren<Text>().text = s;
        }
    }

    public static void regenerateUpgrades()
    {
        for(int x=1; x<=3; x++)
        {
            Upgrade u = new Upgrade(newUpgradeID());
            upgradeShopInv[x - 1] = u;
            GameObject shopupgrade = GameObject.Find("shopupgrade" + x);
            if (shopupgrade == null)
            {
                int multi = disabledOrder2.IndexOf(x);
                disabledOrder2.RemoveAt(multi);
                shopupgrade = disabledObjects2[0 + 4 * multi] as GameObject;
                shopupgrade.SetActive(true);
                GameObject a = disabledObjects2[1 + 4 * multi] as GameObject;
                GameObject b = disabledObjects2[2 + 4 * multi] as GameObject;
                GameObject c = disabledObjects2[3 + 4 * multi] as GameObject;
                for(int i=0; i<=3; i++)
                {
                    disabledObjects2.RemoveAt(4 * multi);
                }
                a.SetActive(true);
                b.SetActive(true);
                c.SetActive(true);
            }
            else
            {
                shopupgrade.SetActive(true);
                GameObject.Find("Upgrade" + x + "Name").SetActive(true);
                GameObject.Find("Upgrade" + x + "Price").SetActive(true);
                GameObject.Find("Upgrade" + x + "Button").SetActive(true);
            }
            SpriteRenderer sr = shopupgrade.GetComponent<SpriteRenderer>();
            sr.sprite = u.getSprite();

            int starVal = u.getStarVal();
            for (int j = 1; j <= 5; j++)
            {
                Sprite star;
                if (j <= starVal)
                {
                    star = Resources.Load<Sprite>("fullstar");
                }
                else
                {
                    star = Resources.Load<Sprite>("emptystar");
                }
                GameObject ratingStar = GameObject.Find(x + "star" + j + "upgrade");

                SpriteRenderer starSR = ratingStar.GetComponent<SpriteRenderer>();
                starSR.sprite = star;

            }
            string sname = u.getName();
            int sprice = u.getValue();
            GameObject.Find("Upgrade" + x + "Name").GetComponentInChildren<Text>().text = sname;
            GameObject.Find("Upgrade" + x + "Price").GetComponentInChildren<Text>().text = "$" + sprice;

        }
    }

    public static void purchaseUpgrade(int x)
    {
        Upgrade s = upgradeShopInv[x] as Upgrade;
        if (!Input.GetKeyDown(KeyCode.Space) && WealthManager.getWealth()-s.getValue()>=0)
        {
            WealthManager.addWealth(-s.getValue());
            InventoryManager.addUpgrade(s);
            upgradeShopInv.Remove(x);
            int k = x + 1;
            disabledObjects2.Add(GameObject.Find("shopupgrade" + k));
            GameObject.Find("shopupgrade" + k).SetActive(false);
            disabledObjects2.Add(GameObject.Find("Upgrade" + k + "Name"));
            GameObject.Find("Upgrade" + k + "Name").SetActive(false);
            disabledObjects2.Add(GameObject.Find("Upgrade" + k + "Price"));
            GameObject.Find("Upgrade" + k + "Price").SetActive(false);
            disabledObjects2.Add(GameObject.Find("Upgrade" + k + "Button"));
            GameObject.Find("Upgrade" + k + "Button").SetActive(false);
            disabledOrder2.Add(k);
        }
    }

    public static int newUpgradeID()
    {
        int id = 0;
        double val = Random.Range(0, 20515);
        if (val < 2000)
        {
            id = 0;
        }
        else if(val < 4000){
            id = 1;
        }
        else if (val < 5000)
        {
            id = 2;
        }
        else if (val < 6000)
        {
            id = 3;
        }
        else if (val < 7000)
        {
            id = 4;
        }
        else if (val < 7500)
        {
            id = 5;
        }
        else if (val < 7850)
        {
            id = 6;
        }
        else if (val < 7995)
        {
            id = 7;
        }
        else if (val < 8000)
        {
            id = 8;
        }
        else if (val < 10000)
        {
            id = 9;
        }
        else if (val < 11000)
        {
            id = 10;
        }
        else if (val < 12000)
        {
            id = 11;
        }
        else if (val < 13500)
        {
            id = 12;
        }
        else if (val < 15000)
        {
            id = 13;
        }
        else if (val < 15500)
        {
            id = 14;
        }
        else if (val < 16000)
        {
            id = 15;
        }
        else if (val < 16350)
        {
            id = 16;
        }
        else if (val < 16700)
        {
            id = 17;
        }
        else if (val < 16797)
        {
            id = 18;
        }
        else if (val < 17000)
        {
            id = 19;
        }
        else if (val < 18000)
        {
            id = 20;
        }
        else if (val < 20000)
        {
            id = 21;
        }
        else if (val < 20100)
        {
            id = 22;
        }
        else if (val < 20300)
        {
            id = 23;
        }
        else if (val < 20500)
        {
            id = 24;
        }
        else if (val < 20502)
        {
            id = 25;
        }
        else if (val < 20510)
        {
            id = 26;
        }
        else if (val < 20513)
        {
            id = 27;
        }
        else if (val < 20515)
        {
            id = 28;
        }
        else
        {
            id = 0;
        }
        if (GlobalValues.forcedUpgrade >= 0 && GlobalValues.forcedUpgrade <= 28)
        {
            id = GlobalValues.forcedUpgrade;
        }
        return id;
    }
}
