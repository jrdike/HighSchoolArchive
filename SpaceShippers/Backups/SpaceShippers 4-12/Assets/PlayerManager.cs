using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    // Start is called before the first frame update
    static Sprite shipSprite = null;
    static bool updating = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (updating)
        {
            GetComponent<SpriteRenderer>().sprite = shipSprite;
            transform.position = MissionOperator.defaultPosition;
            updating = false;
        }
    }

    public static void reset(Sprite s)
    {
       shipSprite = s;
       updating = true;
    }
}
