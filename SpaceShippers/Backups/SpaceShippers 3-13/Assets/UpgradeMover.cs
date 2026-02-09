using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeMover : MonoBehaviour
{
    // Start is called before the first frame update
    int x;
    GameObject SellButton;
    GameObject UpButton;
    GameObject SellPrice;
    GameObject UpgradePrice;
    bool touchingBox = false;
    void Start()
    {
        x = (int)(((transform.position.y/1.25) - 1) / -0.75) + 1;
        UpButton = GameObject.Find("UpgradeUp" + x);
        SellButton = GameObject.Find("SellUp" + x);
        SellPrice = GameObject.Find("SellPrice" + x);
        UpgradePrice = GameObject.Find("UpgradePrice" + x);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        UpButton.SetActive(false);
        SellButton.SetActive(false);
        SellPrice.SetActive(false);
        UpgradePrice.SetActive(false);
        GameObject.Find("MenuOperator").SendMessage("moveUpgrade", x, SendMessageOptions.RequireReceiver);
    }
    private void OnMouseUp()
    {
        UpButton.SetActive(true);
        SellButton.SetActive(true);
        SellPrice.SetActive(true);
        UpgradePrice.SetActive(true);
        GameObject.Find("MenuOperator").SendMessage("stopMoveUpgrade", x, SendMessageOptions.RequireReceiver);
    }
}
