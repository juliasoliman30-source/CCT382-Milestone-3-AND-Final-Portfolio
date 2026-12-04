using UnityEngine;

public class WinZone : MonoBehaviour
{
    public GameEventSO winEvent;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) winEvent.Raise();
    }
}
