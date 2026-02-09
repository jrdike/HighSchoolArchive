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
        if (Input.GetKeyUp(KeyCode.Space))
        {
            RegenerateStuff();
        }
    }

    public static void RegenerateStuff()
    {
        ShopManager.regenerateShips();
        ShopManager.regenerateUpgrades();
    }

    public static void newGenerateStuff()
    {
        ShopManager.generateShips();
        ShopManager.generateUpgrades();
    }
}
