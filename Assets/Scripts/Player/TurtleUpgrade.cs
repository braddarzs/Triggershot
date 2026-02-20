using UnityEngine;

public class TurtleUpgrade : MonoBehaviour
{
    private float timeToTurtle;
    private SO_Buff stationaryPlayerBuff;
    private SO_Buff stationaryWeaponBuff;
    private GameObject player;
    private PlayerStatsHandler playerStatsHandler;

    private float stationaryTimer;
    private Vector3 lastPosition;
    private bool buffApplied;

    public void Init(GameObject p, float time, SO_Buff playerBuff, SO_Buff weaponBuff)
    {
        player = p;
        playerStatsHandler = player.GetComponent<PlayerStatsHandler>();
        timeToTurtle = time;
        stationaryPlayerBuff = playerBuff;
        stationaryWeaponBuff = weaponBuff;

        lastPosition = player.transform.position;
        stationaryTimer = 0f;
        buffApplied = false;
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 currentPos = player.transform.position;

        bool isMoving = Vector3.Distance(currentPos, lastPosition) > 0.001f;

        if (isMoving)
        {
            stationaryTimer = 0f;

            if (buffApplied)
            {
                playerStatsHandler.statsHandler.RemoveBuff(playerStatsHandler.activeBuffs,stationaryPlayerBuff);
                playerStatsHandler.statsHandler.RemoveBuff(playerStatsHandler.activeBuffs,stationaryWeaponBuff);
                buffApplied = false;
            }
        }
        else
        {
            stationaryTimer += Time.deltaTime;

            if (!buffApplied && stationaryTimer >= timeToTurtle)
            {
                playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs, stationaryPlayerBuff);
                playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs, stationaryWeaponBuff);
                buffApplied = true;
            }
        }

        lastPosition = currentPos;
    }
}
