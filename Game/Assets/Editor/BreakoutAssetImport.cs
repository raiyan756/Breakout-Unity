using UnityEditor;
public sealed class BreakoutAssetImport : AssetPostprocessor
{
    public static void EnsureOcclusionMaterial(){const string path="Assets/Resources/Breakout/Occlusion.mat";var m=AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(path);if(m==null){m=new UnityEngine.Material(UnityEngine.Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}m.SetFloat("_Surface",1);m.SetFloat("_ZWrite",0);m.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);m.SetFloat("_DstBlend",(float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.renderQueue=3000;EditorUtility.SetDirty(m);}
    private void OnPreprocessTexture(){if(!assetPath.Contains("Resources/Breakout/"))return;var t=(TextureImporter)assetImporter;bool paving=assetPath.EndsWith("Paving.png");t.maxTextureSize=assetPath.EndsWith("Map.png")?2048:1024;t.mipmapEnabled=paving;t.wrapMode=paving?UnityEngine.TextureWrapMode.Repeat:UnityEngine.TextureWrapMode.Clamp;t.textureCompression=TextureImporterCompression.Compressed;t.alphaIsTransparency=!paving;}
}
