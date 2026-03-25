using UnityEngine;

public class MinionDeathNotifier : MonoBehaviour
{
    public Boss1Pattern boss;

    private void OnDestroy()
    {
        if (boss != null)
        {
            boss.OnMinionDied();
        }
    }
}
