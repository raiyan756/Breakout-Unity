using System.Collections.Generic;
using UnityEngine;

// Camera occlusion volumes: solid scenery always remains fully opaque.
public sealed class BreakoutOccluder : MonoBehaviour
{
    public float Opacity=>1;
    private static readonly List<BreakoutOccluder> active=new List<BreakoutOccluder>();
    private Bounds bounds;private bool ready;private Vector3 lastPosition;
    private void OnEnable(){if(!active.Contains(this))active.Add(this);}
    private void Start(){var surfaces=GetComponentsInChildren<Renderer>();if(surfaces.Length==0)return;bounds=surfaces[0].bounds;foreach(var surface in surfaces)bounds.Encapsulate(surface.bounds);bounds.Expand(.1f);lastPosition=transform.position;ready=true;}
    private void OnDisable(){active.Remove(this);}
    public static bool BlocksView(Vector3 from,Vector3 target){var delta=target-from;var ray=new Ray(from,delta.normalized);foreach(var item in active){if(item==null||!item.ready)continue;var moved=item.transform.position-item.lastPosition;item.bounds.center+=moved;item.lastPosition=item.transform.position;if(item.bounds.IntersectRay(ray,out float distance)&&distance<delta.magnitude-.2f)return true;}return false;}
}
