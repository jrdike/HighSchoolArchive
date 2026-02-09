using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    // Start is called before the first frame update
    static int turn = 0;
    static int endTurn = -1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void addTurn()
    {
        turn++;
    }

    public static int getTurn()
    {
        return turn;
    }

    public static void setEndTurn()
    {
        endTurn = turn + 1;
    }

    public static void resetEndTurn()
    {
        endTurn = -1;
    }

    public static int getEndTurn()
    {
        return endTurn;
    }

    public static bool isOver()
    {
        return (turn > endTurn && endTurn >= 0) ? true : false;
    }
}
