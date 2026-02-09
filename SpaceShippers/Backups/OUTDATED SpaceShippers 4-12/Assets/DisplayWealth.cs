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
            if(WealthManager.getWealth() < 0)
            {
                GameObject.Find("NetworthValue").GetComponentInChildren<Text>().text = "-$" + System.Math.Abs(WealthManager.getWealth());
                GameObject.Find("NetworthValue").GetComponentInChildren<Text>().color = Color.red;
            }
            else
            {
                GameObject.Find("NetworthValue").GetComponentInChildren<Text>().text = "$" + WealthManager.getWealth();
                GameObject.Find("NetworthValue").GetComponentInChildren<Text>().color = Color.white;
            }
            GameObject.Find("LossValue").GetComponentInChildren<Text>().text = "$" + WealthManager.getLoss() + "/mission";
        }
    }
}
