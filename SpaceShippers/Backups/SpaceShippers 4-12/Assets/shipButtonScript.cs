using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shipButtonScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void clicked(int i)
    {
        int k = i - 1;
        ShopManager.purchaseShip(k);
    }

    public void clicked2(int i)
    {
        int k = i - 1;
        ShopManager.purchaseUpgrade(k);
    }
}
