
using UnityEngine;
using UnityEngine.UI;
using static MeshGenerator;




public class MapDisplay : MonoBehaviour
{
    public Renderer textureRenderer;
    public MeshFilter meshFilter; 
    public MeshRenderer meshRenderer;
    public void DrawTexture(Texture2D texture) {
        textureRenderer.sharedMaterial.mainTexture = texture;
        textureRenderer.transform.localScale = new Vector3(texture.width, 1, texture.height);
    }
    //assumes mesh filter and mesh renderer components are attached to the same game object
    //takes in mesh and texture to apply to mesh
    public void DrawMesh(MeshData meshData, Texture2D texture) {
        //set mesh to mesh filter
        meshFilter.sharedMesh = meshData.CreateMesh();
        //set texture to mesh renderer must use shared material to avoid creating new material instance
        meshRenderer.sharedMaterial.mainTexture = texture;

    }
}
