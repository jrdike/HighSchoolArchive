using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Regenerate : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space) && ClickScript.x == 0 && GlobalValues.refreshEnabled)
        {
            RegenerateStuff();
        }
        if (GlobalValues.debugMode)
        {
            GlobalValues.refreshEnabled = true;
            GlobalValues.damageDisabled = true;
            GlobalValues.wealthAdding = true;
        }
    }

    public static void RegenerateStuff()
    {
        ShopManager.regenerateShips();
        ShopManager.regenerateUpgrades();
        MissionMenuManager.regenerateMissions();
    }

    public static void newGenerateStuff()
    {
        ShopManager.generateShips();
        ShopManager.generateUpgrades();
        MissionMenuManager.regenerateMissions();
    }

}
