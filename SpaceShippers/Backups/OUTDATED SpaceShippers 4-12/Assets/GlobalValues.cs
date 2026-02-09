using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalValues : MonoBehaviour
{
    // Start is called before the first frame update

    public static float ProfitCoefficient = 0.3f; 
    //What Starting Wealth gets multiplied by to determine profit

    public static int ProfitFactor = 50;
    //What profit gets divided by before storage is factored in (profit = Initial profit * storage / ProfitFactor)

    public static long startingWealth = 50000;
    //The initial amount of funds

    public static long riskWealth = 50000;
    //The lowest amount of wealth that will be calculated as a startingWealth value

    public static float damageFactor = 3f;
    //How much damage is done per frame, dependent on difficulty, up to 5 / damageFactor.

    public static float speedFactor = 1000f;
    //The factor by which speed is divided by (actual speed = shipspeed / speedFactor)

    public static float projectileSpeed = 6f;
    //The default projectile speed, which is multiplied by the difficulty

    public static float defaultProjectileSpeed = 6f;
    //The permanent default projectile speed, which is unchanging

    public static float endingTime = 5f;
    //The time after which no new projectiles will spawn

    public static int forcedPattern = -1;
    //Forces a specific pattern to occur if greater than or equal to 0 and less than or equal to 42

    public static int forcedShip = -1;
    //Forces a specific ship to generate if greater than or equal to 0 and less than or equal to 5

    public static int forcedUpgrade = -1;
    //Forces a specific upgrade to generate if greater than or equal to 0 and less than or equal to 28

    public static int forcedTime = -1;
    //Forces a specific time to generate if in the range of 0 and 600 (based on factors of 100)

    public static int forcedDiff = -1;
    //Forces a specific difficulty if greater than or equal to 0 (Easy: 0-59, Normal: 60-119, Hard: 120-179, Ridiculous: 180-209, Ludicrous: 210-213, Instant Death: 214+)

    public static bool debugMode = false;
    //Debug Mode (enables all of the below variables)

    public static bool refreshEnabled = false;
    //Enables shop refreshes

    public static bool wealthAdding = false;
    //Allows for the add wealth cheat

    public static bool damageDisabled = false;
    //Disables damage
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
