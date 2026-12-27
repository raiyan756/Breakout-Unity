using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class ChapterPreview
{
    private const string Path="Tools/Breakout/Preview/";
    private const string OriginalScene="Breakout.PreviousStartScene";
    static ChapterPreview()
    {
        EditorApplication.playModeStateChanged+=state=>{
            if(state==PlayModeStateChange.EnteredEditMode)Restore();
        };
        if(!EditorApplication.isPlayingOrWillChangePlaymode)Restore();
    }

    [MenuItem(Path+"01 Breakout")] static void One()=>Open(1);
    [MenuItem(Path+"02 Operation Lifeline")] static void Two()=>Open(2);
    [MenuItem(Path+"03 River of Fury")] static void Three()=>Open(3);
    [MenuItem(Path+"04 The Lost Jungle")] static void Four()=>Open(4);
    [MenuItem(Path+"05 Edge of Death")] static void Five()=>Open(5);
    [MenuItem(Path+"06 Midnight Express")] static void Six()=>Open(6);
    [MenuItem(Path+"07 Dust Storm")] static void Seven()=>Open(7);
    [MenuItem(Path+"08 Underground Zero")] static void Eight()=>Open(8);
    [MenuItem(Path+"09 City Under Siege")] static void Nine()=>Open(9);
    [MenuItem(Path+"10 Wings of Freedom")] static void Ten()=>Open(10);

    [MenuItem(Path+"11 Airport Under Siege")] static void Preview11()=>Open(11);
    [MenuItem(Path+"12 Frozen Frontier")] static void Preview12()=>Open(12);
    [MenuItem(Path+"13 Prison Break")] static void Preview13()=>Open(13);
    [MenuItem(Path+"14 Highway Havoc")] static void Preview14()=>Open(14);
    [MenuItem(Path+"15 Into the Deep")] static void Preview15()=>Open(15);
    [MenuItem(Path+"16 The Dead City")] static void Preview16()=>Open(16);
    [MenuItem(Path+"17 Sky Hunters")] static void Preview17()=>Open(17);
    [MenuItem(Path+"18 Temple of Shadows")] static void Preview18()=>Open(18);
    [MenuItem(Path+"19 Volcanic Island")] static void Preview19()=>Open(19);
    [MenuItem(Path+"20 The Final Reckoning")] static void Preview20()=>Open(20);

    private static void Open(int number)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling){
            Debug.LogWarning("Stop Play mode and let Unity finish compiling before choosing a preview.");
            return;
        }
        var scene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Adventure.unity");
        if(scene==null){Debug.LogError("Missing Adventure scene");return;}
        var previous=EditorSceneManager.playModeStartScene;
        SessionState.SetString(OriginalScene,previous!=null?AssetDatabase.GetAssetPath(previous):"");
        SessionState.SetInt(DhakaSaveStore.PreviewKey,number);
        EditorSceneManager.playModeStartScene=scene;
        EditorApplication.EnterPlaymode();
    }
    private static void Restore()
    {
        if(SessionState.GetInt(DhakaSaveStore.PreviewKey,0)==0)return;
        string path=SessionState.GetString(OriginalScene,"");
        EditorSceneManager.playModeStartScene=path.Length==0?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
        SessionState.EraseInt(DhakaSaveStore.PreviewKey);
        SessionState.EraseString(OriginalScene);
    }
}
