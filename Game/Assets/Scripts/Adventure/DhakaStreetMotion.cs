using UnityEngine;
public sealed class DhakaStreetMotion : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 0, 5);
    public float speed = 0.2f;
    private Vector3 origin;
    private void Start() => origin = transform.position;
    private void Update() => transform.position = origin + offset * Mathf.Sin(Time.time * speed);
}

