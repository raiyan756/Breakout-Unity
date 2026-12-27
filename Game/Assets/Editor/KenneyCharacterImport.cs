using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class KenneyCharacterImport
{
    const string Source="Assets/ThirdParty/Kenney/Protagonists";
    const string Output="Assets/Resources/Characters";
    public static void Prepare()
    {
        Directory.CreateDirectory(Output);
        AssetDatabase.Refresh();
        foreach(var path in Directory.GetFiles(Source,"*.fbx",SearchOption.AllDirectories)){
            var importer=(ModelImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
            importer.animationType=ModelImporterAnimationType.Legacy;
            importer.importAnimation=true;importer.materialImportMode=ModelImporterMaterialImportMode.None;
            importer.animationCompression=ModelImporterAnimationCompression.Off;
            importer.SaveAndReimport();
        }
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Source+"/Models/character-medium.fbx");
        foreach(string role in new[]{"Player","Enemy"}){
            var root=new GameObject(role+" / Kenney");
            var body=UnityEngine.Object.Instantiate(model,root.transform);body.name="Rig";
            var animator=body.GetComponent<Animator>();if(animator!=null)UnityEngine.Object.DestroyImmediate(animator);
            var animation=body.GetComponent<Animation>()??body.AddComponent<Animation>();animation.playAutomatically=false;
            foreach(string name in new[]{"idle","run","walk","punch","death"}){
                var imported=AssetDatabase.LoadAllAssetsAtPath(Source+"/Animations/"+name+".fbx").OfType<AnimationClip>().First(c=>!c.name.StartsWith("__preview__"));
                string clipPath=Output+"/"+name+".anim";
                var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                if(clip==null){clip=new AnimationClip();AssetDatabase.CreateAsset(clip,clipPath);}
                EditorUtility.CopySerialized(imported,clip);clip.name=name;clip.legacy=true;
                // FBX export contains object-level scale/rotation tracks. Keep the imported rig
                // transform and animate its bones only, or the whole body balloons on playback.
                foreach(var binding in AnimationUtility.GetCurveBindings(clip)){
                    var curve=AnimationUtility.GetEditorCurve(clip,binding);AnimationUtility.SetEditorCurve(clip,binding,null);
                    if(string.IsNullOrEmpty(binding.path))continue;
                    var mapped=binding;mapped.path="Root/"+binding.path;AnimationUtility.SetEditorCurve(clip,mapped,curve);
                }
                animation.AddClip(clip,name);animation[name].wrapMode=name=="death"?WrapMode.ClampForever:name=="punch"?WrapMode.Once:WrapMode.Loop;
                Debug.Log("KENNEY_CLIP "+name+" length="+clip.length+" binding="+AnimationUtility.GetCurveBindings(clip).FirstOrDefault().path);
            }
            animation.clip=animation.GetClip("idle");animation.Play("idle");animation.Sample();
            var renderers=body.GetComponentsInChildren<SkinnedMeshRenderer>();
            var bounds=new Bounds();bool firstVertex=true;
            foreach(var r in renderers){var baked=new Mesh();r.BakeMesh(baked,true);foreach(var vertex in baked.vertices){var point=r.transform.TransformPoint(vertex);if(firstVertex){bounds=new Bounds(point,Vector3.zero);firstVertex=false;}else bounds.Encapsulate(point);}UnityEngine.Object.DestroyImmediate(baked);}
            float scale=2.1f/bounds.size.y;body.transform.localScale*=scale;
            body.transform.localPosition=Vector3.up*(-bounds.min.y*scale);
            string texturePath=Source+"/Skins/"+(role=="Player"?"adventurer":"criminal-masculine")+".png";
            var textureImporter=(TextureImporter)AssetImporter.GetAtPath(texturePath);textureImporter.maxTextureSize=1024;textureImporter.mipmapEnabled=true;textureImporter.SaveAndReimport();
            string materialPath=Output+"/"+role+".mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if(material==null){material=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(material,materialPath);}
            material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));material.SetColor("_BaseColor",Color.white);material.SetFloat("_Smoothness",.12f);
            foreach(var r in renderers){r.sharedMaterial=material;r.updateWhenOffscreen=false;}
            if(role=="Player"){
                const string silhouettePath=Output+"/PlayerOcclusion.mat";
                var silhouette=AssetDatabase.LoadAssetAtPath<Material>(silhouettePath);
                if(silhouette==null){silhouette=new Material(Shader.Find("Breakout/Player Occlusion"));AssetDatabase.CreateAsset(silhouette,silhouettePath);}
                foreach(var r in renderers){var hint=new GameObject("Player behind cover").AddComponent<SkinnedMeshRenderer>();hint.transform.SetParent(r.transform,false);hint.sharedMesh=r.sharedMesh;hint.bones=r.bones;hint.rootBone=r.rootBone;hint.localBounds=r.localBounds;hint.sharedMaterial=silhouette;hint.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;hint.receiveShadows=false;}
            }
            PrefabUtility.SaveAsPrefabAsset(root,Output+"/"+role+".prefab");
            Debug.Log("KENNEY_MODEL "+role+" scale="+scale+" bounds="+bounds+" bones="+string.Join(",",body.GetComponentsInChildren<Transform>().Select(t=>t.name)));
            UnityEngine.Object.DestroyImmediate(root);
        }
        AssetDatabase.SaveAssets();
    }
    public static void PrepareAndBuild(){Prepare();ActionSetup.Build();}
    public static void PrepareAndBuildAndroid(){Prepare();AndroidBuild.Build();}
}
