using System.Collections.Generic;
using UnityEngine;

public sealed class DhakaRouteGuide : MonoBehaviour
{
    public DhakaAdventure game;
    public Material routeMaterial;
    private LineRenderer route;
    private Transform marker;
    private float refresh;

    private void Start()
    {
        var line = new GameObject("Blue route");
        route = line.AddComponent<LineRenderer>();
        route.sharedMaterial = routeMaterial;
        route.startWidth = route.endWidth = 0.15f;
        route.numCornerVertices = 4;
        route.numCapVertices = 4;
        route.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var target = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        target.name = "Current destination";
        Destroy(target.GetComponent<Collider>());
        target.GetComponent<Renderer>().sharedMaterial = routeMaterial;
        marker = target.transform;
        marker.localScale = new Vector3(1.3f, 0.03f, 1.3f);
    }

    private void Update()
    {
        bool visible = game.Started && !game.IsFinished && game.Target != null && !game.InAction;
        route.enabled = visible;
        marker.gameObject.SetActive(visible);
        if (!visible) return;
        Vector3 target = game.Target.transform.position;
        marker.position = new Vector3(target.x, 0.1f, target.z);
        marker.localScale = Vector3.Scale(new Vector3(1.3f, 0.03f, 1.3f),
            new Vector3(1 + Mathf.Sin(Time.time * 3) * .12f, 1, 1 + Mathf.Sin(Time.time * 3) * .12f));
        if (Time.time < refresh) return;
        refresh = Time.time + .25f;
        Vector3 player = game.player.transform.position;
        float fromLane = player.x < 0 ? -8 : 8;
        float toLane = target.x < 0 ? -8 : 8;
        var points = new List<Vector3> { Flat(player), new Vector3(fromLane, .12f, player.z) };
        if (fromLane != toLane)
        {
            float crossing = -40;
            float best = float.MaxValue;
            foreach (float candidate in new[] { -40f, -12f, 10f, 37f, 52f })
            {
                float cost = Mathf.Abs(player.z - candidate) + Mathf.Abs(target.z - candidate);
                if (cost < best) { best = cost; crossing = candidate; }
            }
            points.Add(new Vector3(fromLane, .12f, crossing));
            points.Add(new Vector3(toLane, .12f, crossing));
        }
        points.Add(new Vector3(toLane, .12f, target.z));
        points.Add(Flat(target));
        route.positionCount = points.Count;
        route.SetPositions(points.ToArray());
    }

    private static Vector3 Flat(Vector3 point) => new Vector3(point.x, .12f, point.z);
}
