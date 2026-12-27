using UnityEngine;

public sealed class DhakaFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(10, 15, -13);
    public float smoothing = 8;
    private Renderer[] cutaways;

    private void Start()
    {
        cutaways = System.Array.FindAll(FindObjectsByType<Renderer>(FindObjectsSortMode.None),
            item => item.name == "Shop building" || item.name == "Canopy" || item.name == "Roof tank");
        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }

    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset,
            1 - Mathf.Exp(-smoothing * Time.deltaTime));
        Vector3 destination = target.position + Vector3.up * 0.4f;
        Vector3 direction = destination - transform.position;
        var ray = new Ray(transform.position, direction.normalized);
        foreach (var item in cutaways)
        {
            bool blocksPlayer = item.bounds.IntersectRay(ray, out float distance) && distance < direction.magnitude - 0.25f;
            item.enabled = !blocksPlayer;
        }
    }
}

