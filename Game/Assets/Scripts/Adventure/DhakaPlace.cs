using UnityEngine;

public enum DhakaPlaceKind
{
    Bus, Rickshaw, Tea, Charge, Stamp, Job, JobDrop, Office, SafeSpot, Encounter, Action
}

public sealed class DhakaPlace : MonoBehaviour
{
    public string id;
    public string title;
    public DhakaPlaceKind kind;
    public float radius = 3;
}


