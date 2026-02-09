using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayWealth : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameObject.Find("NetworthValue").GetComponentInChildren<Text>().text = "$"+WealthManager.getWealth();
        GameObject.Find("LossValue").GetComponentInChildren<Text>().text = "$" + WealthManager.getLoss()+"/mission";
    }

    // Update is called once per frame
    void Update()
    {
        if (GameObject.Find("NetworthValue") != null)
        {
            GameObject.Find("NetworthValue").GetComponentInChildren<Text>().text = "$" + WealthManager.getWealth();
            GameObject.Find("LossValue").GetComponentInChildren<Text>().text = "$" + WealthManager.getLoss() + "/mission";
        }
    }
}
