using System.Collections.Generic;
using UnityEngine;

// Short local paths around solid cover. Replans are staggered; actors and loot never block the grid.
public sealed class EscapeEnemyNavigation
{
    private readonly List<Vector3> path=new List<Vector3>();
    private readonly Collider[] overlaps=new Collider[24];
    private readonly RaycastHit[] hits=new RaycastHit[24];
    private float nextPlan,clearance=.55f;
    private Vector3 destination;
    private const float Cell=1.25f;
    public Vector3 Steer(EscapeActor actor,Vector3 target)
    {
        clearance=actor.motor.radius+.04f;var start=actor.transform.position-Vector3.up*actor.BaseOffset;target.y=start.y;
        if(Clear(start,target)){path.Clear();return (target-start).normalized;}
        if(Time.time>=nextPlan&&(path.Count==0||(target-destination).sqrMagnitude>4)){destination=target;nextPlan=Time.time+1.1f+Mathf.Abs(actor.spawn.x%3)*.07f;Plan(actor,start,target);}
        while(path.Count>0&&(path[0]-start).sqrMagnitude<.35f)path.RemoveAt(0);
        if(path.Count==0)return Vector3.zero;
        if(!Clear(start,path[0])){path.Clear();return Vector3.zero;}
        return (path[0]-start).normalized;
    }
    private bool Solid(Collider collider)=>!collider.isTrigger&&collider.GetComponentInParent<EscapeActor>()==null;
    private bool Clear(Vector3 a,Vector3 b){var delta=b-a;int n=Physics.SphereCastNonAlloc(a+Vector3.up*1.05f,clearance,delta.normalized,hits,delta.magnitude,~0,QueryTriggerInteraction.Ignore);for(int i=0;i<n;i++)if(Solid(hits[i].collider))return false;return true;}
    private bool Free(Vector3 p){int n=Physics.OverlapCapsuleNonAlloc(p+Vector3.up*(clearance+.06f),p+Vector3.up*1.5f,clearance,overlaps,~0,QueryTriggerInteraction.Ignore);for(int i=0;i<n;i++)if(Solid(overlaps[i]))return false;return true;}
    private void Plan(EscapeActor actor,Vector3 start,Vector3 target)
    {
        path.Clear();float x0=Mathf.Floor((Mathf.Min(start.x,target.x)-7)/Cell)*Cell,z0=Mathf.Floor((Mathf.Min(start.z,target.z)-7)/Cell)*Cell;
        int w=Mathf.Min(48,Mathf.CeilToInt((Mathf.Abs(target.x-start.x)+14)/Cell)+1),h=Mathf.Min(48,Mathf.CeilToInt((Mathf.Abs(target.z-start.z)+14)/Cell)+1),count=w*h;
        int Index(Vector3 p)=>Mathf.Clamp(Mathf.RoundToInt((p.z-z0)/Cell),0,h-1)*w+Mathf.Clamp(Mathf.RoundToInt((p.x-x0)/Cell),0,w-1);
        Vector3 Position(int i)=>new Vector3(x0+(i%w)*Cell,start.y,z0+(i/w)*Cell);
        int first=Index(start),last=Index(target);var cost=new float[count];var parent=new int[count];var closed=new bool[count];var free=new sbyte[count];for(int i=0;i<count;i++){cost[i]=float.MaxValue;parent[i]=-1;}
        bool Walkable(int i){if(i==first)return true;if(free[i]==0)free[i]=(sbyte)(Free(Position(i))?1:-1);return free[i]>0;}
        if(!Walkable(last)){int fallback=-1;float nearest=float.MaxValue;int tx=last%w,tz=last/w;for(int dz=-3;dz<=3;dz++)for(int dx=-3;dx<=3;dx++){int x=tx+dx,z=tz+dz;if(x<0||x>=w||z<0||z>=h)continue;int candidate=z*w+x;float distance=(Position(candidate)-target).sqrMagnitude;if(distance<nearest&&Walkable(candidate)){nearest=distance;fallback=candidate;}}if(fallback<0)return;last=fallback;}var open=new List<int>{first};cost[first]=0;int limit=900;
        while(open.Count>0&&limit-->0){int slot=0;float best=float.MaxValue;for(int i=0;i<open.Count;i++){float score=cost[open[i]]+Vector3.Distance(Position(open[i]),Position(last));if(score<best){best=score;slot=i;}}int at=open[slot];open.RemoveAt(slot);if(at==last){var reverse=new List<Vector3>();while(at!=first&&at>=0){reverse.Add(Position(at));at=parent[at];}reverse.Reverse();path.AddRange(reverse);return;}closed[at]=true;int ax=at%w,az=at/w;
            for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++){if(dx==0&&dz==0)continue;int x=ax+dx,z=az+dz;if(x<0||x>=w||z<0||z>=h)continue;int next=z*w+x;if(closed[next]||!Walkable(next))continue;if(dx!=0&&dz!=0&&(!Walkable(az*w+x)||!Walkable(z*w+ax)))continue;float value=cost[at]+Cell*(dx!=0&&dz!=0?1.4142f:1);if(value>=cost[next])continue;cost[next]=value;parent[next]=at;if(!open.Contains(next))open.Add(next);}
        }
    }
}
