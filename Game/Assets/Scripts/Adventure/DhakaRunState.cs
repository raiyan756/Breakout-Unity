using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DhakaRunState
{
    public int version = 1;
    // Keep the original serialized aircraft fields so old checkpoints are lossless.
    public ChapterRecord first,second,third;
    public int chapterLayout;
    public bool legacyFlight;
    public ChapterRecord[] inland;
    public ChapterRecord[] eclipse;
    public ChapterRecord Record(int n)
    {
        if(n>=11&&n<=20){
            if(eclipse==null||eclipse.Length!=10)Array.Resize(ref eclipse,10);
            return eclipse[n-11]??=new ChapterRecord();
        }
        if(n==1)return first??=new ChapterRecord();
        if(n==2)return second??=new ChapterRecord();
        if(n==10)return third??=new ChapterRecord();
        if(n<3||n>9)throw new ArgumentOutOfRangeException(nameof(n));
        if(inland==null||inland.Length!=7)Array.Resize(ref inland,7);
        return inland[n-3]??=new ChapterRecord();
    }
    public void UpgradeChapter()
    {
        if(chapterLayout==0)
        {
            legacyFlight=missionTwoComplete&&(missionThreeStarted||missionThreeComplete||missionThreeCheckpoint>0);
            if(activeCampaignMission==3&&legacyFlight&&(!missionThreeComplete||Record(10).running))
                activeCampaignMission=10;
            chapterLayout=1;
        }
        unlockedMission=missionTwoComplete?3:missionOneComplete?2:1;
        while(unlockedMission>=3&&unlockedMission<10&&Record(unlockedMission).complete)unlockedMission++;
    }
    public int cash = 500;
    public float minutes = 600;
    public float stamina = 100;
    public float battery = 40;
    public float rainEndMinute;
    public bool documents = true;
    public bool stamped;
    public bool parcel;
    public int jobs;
    public int busTrips;
    public int rickshawTrips;
    public int tea;
    public int earned;
    public int spent;
    public int seed;
    public Vector3 position = new Vector3(-5, 1.05f, -39);
    public List<string> resolved = new List<string>();
    public string ending = "";
    public bool actionAccepted, actionActive, actionHasGun, actionCompleted;
    public int actionCheckpoint, actionMagazine, actionReserve;
    public Vector3 actionReturnPosition=new Vector3(0,1.05f,108);
    public bool campaignStarted, missionOneComplete;
    public int missionCheckpoint;
    public int breakoutRevision,breakoutMagazine=12,breakoutReserve=36;
    public int unlockedMission=1;
    public int activeCampaignMission=1;
    public bool missionTwoStarted, missionTwoComplete;
    public int missionTwoCheckpoint;
    public int lifelineRevision,lifelineAlarms,lifelineBestRank,lifelineLastRank;
    public bool lifelineMedical,lifelineAlarm;
    public float lifelineSeconds,lifelineDamage,lifelineBestSeconds,lifelineLastSeconds,lifelineLastDamage;
    public int campaignMagazine=12, campaignReserve=24;
    public int powerCheckpointMagazine=12, powerCheckpointReserve=24;
    public bool missionThreeStarted, missionThreeComplete;
    public int missionThreeCheckpoint;
    public int airfieldMagazine=12, airfieldReserve=24;
    public int airfieldCheckpointMagazine=12, airfieldCheckpointReserve=24;
}

public sealed class DhakaChoice
{
    public string label;
    public Action action;
    public DhakaChoice(string label, Action action)
    {
        this.label = label;
        this.action = action;
    }
}

