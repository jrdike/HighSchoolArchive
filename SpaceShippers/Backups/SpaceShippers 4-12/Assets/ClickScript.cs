using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClickScript : MonoBehaviour
{
    // Start is called before the first frame update
    GameObject shop, ships, ships2, missions, gameover, gameoverbutton, gameoverbutton2,
        canvas, shopstuff, shipstuff, missionstuff, networth, loss;
    public static int x = 0;
    static bool needsRefresh = false;
    void Start()
    {
        shop = GameObject.FindGameObjectWithTag("shop");
        ships = GameObject.FindGameObjectWithTag("ships");
        ships2 = GameObject.FindGameObjectWithTag("ships2");
        missions = GameObject.FindGameObjectWithTag("missions");
        gameover = GameObject.Find("gameover");
        gameoverbutton = GameObject.Find("RetryButton");
        gameoverbutton2 = GameObject.Find("FailButton");
        canvas = GameObject.Find("Canvas");
        shopstuff = GameObject.Find("shopStuff");
        shipstuff = GameObject.Find("shipStuff");
        missionstuff = GameObject.Find("missionStuff");
        networth = GameObject.Find("NetworthValue");
        loss = GameObject.Find("LossValue");
        gameover.SetActive(false);
        gameoverbutton.SetActive(false);
        gameoverbutton2.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            x = (x + 2) % 3;
        }
        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            x = (x + 1) % 3;
        }
        if (needsRefresh)
        {
            x = 0;
            if (GameObject.Find("Canvas") != null)
            {
                Regenerate.RegenerateStuff();
                needsRefresh = false;
            }
        }
        if (WealthManager.getWealth() < 0 && TurnManager.isOver())
        {
            x = -1;
            gameover.SetActive(true);
            shop.SetActive(false);
            ships.SetActive(false);
            ships2.SetActive(false);
            missions.SetActive(false);
            shipstuff.SetActive(false);
            shopstuff.SetActive(false);
            missionstuff.SetActive(false);
            networth.SetActive(false);
            loss.SetActive(false);
            gameoverbutton.SetActive(true);
            gameoverbutton2.SetActive(true);
            gameover.GetComponent<SpriteRenderer>().enabled = true;
        }
        else if(WealthManager.getWealth() < 0 && TurnManager.getEndTurn() < 0)
        {
            TurnManager.setEndTurn();
        }
        else if(WealthManager.getWealth() >= 0)
        {
            TurnManager.resetEndTurn();
        }

        if (x == 0)
        {
            showShop();
        }
        if (x == 1)
        {
            showShips();
        }
        if (x == 2)
        {
            showMissions();
        }

 
    }
    void showShop()
    {
        x = 0;
        shop.SetActive(true);
        ships.SetActive(false);
        ships2.SetActive(false);
        missions.SetActive(false);
        shopstuff.SetActive(true);
        shipstuff.SetActive(false);
        missionstuff.SetActive(false);
    }
    void showShips()
    {
        x = 1;
        shop.SetActive(false);
        ships.SetActive(true);
        ships2.SetActive(true);
        missions.SetActive(false);
        shipstuff.SetActive(true);
        shopstuff.SetActive(false);
        missionstuff.SetActive(false);
    }
    void showMissions()
    {
        x = 2;
        shop.SetActive(false);
        ships.SetActive(false);
        ships2.SetActive(false);
        missions.SetActive(true);
        missionstuff.SetActive(true);
        shopstuff.SetActive(false);
        shipstuff.SetActive(false);
    }

    void resetGame()
    {
        x = 0;
        showShop();
        Regenerate.RegenerateStuff();
        WealthManager.setLoss(0);
        WealthManager.setWealth(50000);
        InventoryManager.clearInventory();
        gameover.SetActive(false);
        gameoverbutton.SetActive(false);
        gameoverbutton2.SetActive(false);
        networth.SetActive(true);
        loss.SetActive(true);
    }

    void quit()
    {
        x = 0;
        showShop();
        Regenerate.RegenerateStuff();
        WealthManager.setLoss(0);
        WealthManager.setWealth(50000);
        InventoryManager.clearInventory();
        gameover.SetActive(false);
        gameoverbutton.SetActive(false);
        gameoverbutton2.SetActive(false);
        networth.SetActive(true);
        loss.SetActive(true);
        SceneManager.LoadScene("Title");
        
    }

    public static void doRegenerate()
    {
        needsRefresh = true;
    }
}
