using UnityEngine;

public class KillCounterSO : ScriptableObject
{
    public int killCount;
    public GameEventSO killEvent;

    private void OnEnable()
    {
        killCount = 0;
    }

    public void RegisterKill(GameObject enemy)
    {
        if (!enemy.CompareTag("Enemy"))
        {
            Debug.LogWarning(enemy.name + " is not tagged 'Enemy', so it did not count");
            return;
        }

        killCount++;

        if (killEvent != null) killEvent.Raise();
    }
}
