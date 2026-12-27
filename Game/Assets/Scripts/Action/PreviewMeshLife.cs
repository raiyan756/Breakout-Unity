using UnityEngine;
public sealed class PreviewMeshLife:MonoBehaviour{
    public Mesh owned;
    void OnDestroy(){if(owned!=null)Destroy(owned);}
}
