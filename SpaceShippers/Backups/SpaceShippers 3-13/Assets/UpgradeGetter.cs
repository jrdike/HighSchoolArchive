using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeGetter : MonoBehaviour
{
    // Start is called before the first frame update
    bool hasBox;
    void Start()
    {
        hasBox = false; 
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(hasBox);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        hasBox = true;
    }


}
