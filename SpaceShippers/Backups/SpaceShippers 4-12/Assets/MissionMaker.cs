using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionMaker : MonoBehaviour
{
    // Start is called before the first frame update
    static double time = 0;
    static MissionManager m;
    void Start()
    {
        m = null;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public static void newMission(Ship s, int difficulty, double timex, long profit, long loss)
    {
        time = timex;
        SceneManager.LoadScene("Mission");
        m = new MissionManager(s, difficulty, time, profit, loss);
        MissionOperator.setManager(m);
    }
}
