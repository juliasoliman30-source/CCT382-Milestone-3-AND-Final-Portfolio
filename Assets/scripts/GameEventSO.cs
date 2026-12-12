using UnityEngine;

public class GameEventSO : ScriptableObject
{
    public event System.Action OnRaised;

    public void Raise()
    {
        Debug.Log("Event raised: " + name);

        if (OnRaised != null) OnRaised();
    }
}
