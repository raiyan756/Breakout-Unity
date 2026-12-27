using System;
using UnityEngine;

[Serializable]
public sealed class ChapterRecord
{
    public float seconds, damage, bestSeconds;
    public int bestStars,bestScore,lastStars,lastScore,retries;
    public bool running,alarmAtDocks;
    public bool started,complete;
    public int checkpoint;
    public bool challengeFailed;
    static readonly int[] par={300,600,260,360,240,330,270,420,450,540,220,190,245,205,220,305,295,240,285,510};
    static readonly string[] goals={"Finish without a retry","Reach POWER without an alarm","Avoid river collisions","Avoid the flood","No falls or rock hits","Duck under every signal","Avoid all wrecks","Never run out of air","Avoid the collapsing roof","Land with at least 50% hull","Evacuate without a retry","Stay warm and keep off thin ice","Avoid the alarm","Avoid crashes","Keep oxygen at 25 or above","Protect the medic","Keep fuel at 22 or above","Read every seal on first try","Avoid lava","Escape without a retry"};
    public static int Target(int n)=>par[n-1];
    public static string Challenge(int n)=>goals[n-1];
    public static string Clock(float time){int s=Mathf.CeilToInt(time);return (s/60)+":"+(s%60).ToString("00");}
    public string Best=>bestStars==0?"":"Best   "+Clock(bestSeconds)+"    /    "+bestScore.ToString("N0")+" pts";
    public void Begin(bool fresh,bool retry)
    {
        if(fresh||!running){seconds=damage=0;alarmAtDocks=challengeFailed=false;retries=0;}
        if(retry)retries++;
        running=true;
    }
    public void Finish(int n,float hull)
    {
        if(!running)return;
        running=false;
        bool challenge=n==1||n==11||n==20?retries==0:n==2?!alarmAtDocks:n==10?hull>=120:!challengeFailed;
        lastStars=1+(seconds<=Target(n)?1:0)+(challenge?1:0);
        lastScore=lastStars*10000+Mathf.Max(0,Mathf.RoundToInt((Target(n)-seconds)*8))+Mathf.Max(0,2000-Mathf.CeilToInt(damage)*5-retries*200);
        bestScore=Mathf.Max(bestScore,lastScore);bestStars=Mathf.Max(bestStars,lastStars);
        if(bestSeconds<=0||seconds<bestSeconds)bestSeconds=seconds;
    }
}
