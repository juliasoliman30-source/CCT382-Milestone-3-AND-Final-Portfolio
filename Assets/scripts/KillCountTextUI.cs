using TMPro;
using UnityEngine;

public class KillCountTextUI : MonoBehaviour
{
    public GameEventSO killEvent;
    public KillCounterSO killCounter;
    public TMP_Text label;

    private void Awake()
    {
        if (label == null) label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        killEvent.OnRaised += Refresh;
    }

    private void OnDisable()
    {
        killEvent.OnRaised -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        label.text = "Kills: " + killCounter.killCount;
    }
}
