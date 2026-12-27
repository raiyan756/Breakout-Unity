using System;
using System.IO;
using UnityEngine;

public static class DhakaSaveStore
{
#if UNITY_EDITOR
    public const string PreviewKey="Breakout.ChapterPreview";
    public static int PreviewMission=>UnityEditor.SessionState.GetInt(PreviewKey,0);
#endif
    public static string SavePath {
        get {
#if UNITY_EDITOR || DEBUG
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-mobile-control-check")>=0){
                string dir=Environment.GetEnvironmentVariable("PHASE_DIR");
                if(!string.IsNullOrEmpty(dir))return Path.Combine(dir,"test-save.json");
            }
#endif
            return DefaultSavePath;
        }
    }
    private static string DefaultSavePath => Path.Combine(Application.persistentDataPath,
        (Array.IndexOf(Environment.GetCommandLineArgs(), "-lifeline-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-mobile-polish-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-mobile-control-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-breakout-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-airfield-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-power-mission-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-power-systems-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-mobile-mission-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-mobile-input-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-adventure-smoke-test") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-adventure-walkthrough") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-clarity-smoke-test") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-integrated-mission-check") >= 0 ||
         Array.IndexOf(Environment.GetCommandLineArgs(), "-integrated-systems-check") >= 0) ? "test-run.json" : Array.IndexOf(Environment.GetCommandLineArgs(),"-fresh-m1-m2")>=0 ? "fresh-m1-m2-v09.json" : Array.IndexOf(Environment.GetCommandLineArgs(),"-m3-preview")>=0 ? "m3-preview-v010.json" : "dhaka-run.json");

    public static bool Write(DhakaRunState state)
    {
#if UNITY_EDITOR
        if(PreviewMission>0)return true;
#endif
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
            string temp = SavePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(state, true));
            if (File.Exists(SavePath))
                File.Replace(temp, SavePath, SavePath + ".bak");
            else
                File.Move(temp, SavePath);
            return true;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is NotSupportedException)
        {
            Debug.LogWarning("Save could not be written: " + error.Message);
            return false;
        }
    }

    public static DhakaRunState Read()
    {
#if UNITY_EDITOR
        if(PreviewMission>0)return null;
#endif
        var state=ReadFile(SavePath) ?? ReadFile(SavePath + ".bak");
        if(state!=null||Path.GetFileName(SavePath)!="dhaka-run.json")return state;
        string old=Path.Combine(Path.GetDirectoryName(Application.persistentDataPath),"A Day in Dhaka","dhaka-run.json");
        return ReadFile(old) ?? ReadFile(old+".bak");
    }

    private static DhakaRunState ReadFile(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            var state = JsonUtility.FromJson<DhakaRunState>(File.ReadAllText(path));
            if (state == null || state.version != 1 || state.resolved == null || state.cash < 0 ||
                !Finite(state.rainEndMinute) || state.rainEndMinute < 0 ||
                !Finite(state.minutes) || state.minutes < 600 || state.minutes > 2000 ||
                !Finite(state.stamina) || state.stamina < 0 || state.stamina > 100 ||
                !Finite(state.battery) || state.battery < 0 || state.battery > 100 ||
                !Finite(state.position.x) || !Finite(state.position.y) || !Finite(state.position.z) ||
                Mathf.Abs(state.position.x) > 31 || state.position.z < -49 || state.position.z > 235 ||
                state.missionCheckpoint<0 || state.missionCheckpoint>2 || state.unlockedMission<0 || state.unlockedMission>10 ||
                state.activeCampaignMission<0 || state.activeCampaignMission>20 || state.missionTwoCheckpoint<0 || state.missionTwoCheckpoint>3 ||
                state.missionThreeCheckpoint<0 || state.missionThreeCheckpoint>3 || state.missionThreeComplete&&!state.missionTwoComplete ||
                state.airfieldMagazine<0 || state.airfieldMagazine>12 || state.airfieldReserve<0 || state.airfieldCheckpointMagazine<0 || state.airfieldCheckpointMagazine>12 || state.airfieldCheckpointReserve<0 ||
                !Finite(state.lifelineSeconds) || state.lifelineSeconds<0 || !Finite(state.lifelineDamage) || state.lifelineDamage<0 || state.lifelineBestRank<0 || state.lifelineBestRank>3 || state.lifelineLastRank<0 || state.lifelineLastRank>3 || !Finite(state.lifelineBestSeconds) || state.lifelineBestSeconds<0 || !Finite(state.lifelineLastSeconds) || state.lifelineLastSeconds<0 || !Finite(state.lifelineLastDamage) || state.lifelineLastDamage<0 ||
                state.breakoutMagazine<0 || state.breakoutMagazine>12 || state.breakoutReserve<0 ||
                state.campaignMagazine<0 || state.campaignMagazine>12 || state.campaignReserve<0 ||
                state.powerCheckpointMagazine<0 || state.powerCheckpointMagazine>12 || state.powerCheckpointReserve<0 ||
                state.missionTwoComplete&&!state.missionOneComplete ||
                state.actionCheckpoint<0 || state.actionCheckpoint>2 || state.actionMagazine<0 || state.actionMagazine>12 || state.actionReserve<0)
                return null;
            state.UpgradeChapter();
            return state;
        }
        catch (Exception error) when (error is IOException || error is ArgumentException || error is UnauthorizedAccessException)
        {
            Debug.LogWarning("Save could not be loaded: " + error.Message);
            return null;
        }
    }

    private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
}
