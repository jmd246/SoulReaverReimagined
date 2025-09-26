using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[ExecuteAlways]
public class PlaneGenerator : MonoBehaviour
{
    [SerializeField] private int width, length;

    [SerializeField][Range(1, 10)] private int octaves;



    [SerializeField]
    private float noiseScale = 1.0f,
        heightMultiplier = 0.5f,
        offsetX = 0,
        offsetY = 0,
        offset = 0,
        lacunarity = 2.0f,
        gain = 0.5f;


    List<PlaneChunk> chunks;
    private PlaneHeightMapper globalHeightMap;
    static Material terrainMaterial;


    private bool isDirty = false;
    private void OnValidate()
    {
        isDirty = true;
    }


    // Start is called before the first frame update
    void Start()
    {
        RebuildMesh();
    }
    void RebuildMesh()
    {

        globalHeightMap = new PlaneHeightMapper();
        globalHeightMap.SetupHeightMap(width + 1, length + 1); // full plane size
        // Destroy all child chunk GameObjects
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child.name.StartsWith("Chunk_"))
            {
                DestroyImmediate(child.gameObject);
            }
        }
        // Clear the chunk list
        if (chunks == null)
            chunks = new List<PlaneChunk>();
        else
            chunks.Clear();

        int chunkSize = 128; // Example size
        int numChunksX = Mathf.CeilToInt((float)width / chunkSize);
        int numChunksZ = Mathf.CeilToInt((float)length / chunkSize);

        for (int cx = 0; cx < numChunksX; cx++)
        {
            for (int cz = 0; cz < numChunksZ; cz++)
            {

                PlaneChunk chunk = new PlaneChunk();
                chunk.chunkX = cx;
                chunk.ChunkZ = cz;
                chunk.chunkObject = new GameObject($"Chunk_{cx}_{cz}");
                chunk.chunkObject.transform.parent = this.transform;
                chunk.chunkObject.transform.position = new Vector3(cx * chunkSize, 0, cz * chunkSize);

                // Generate mesh data for this chunk
                List<Vector3> chunkVertices;
                List<int> chunkTriangles;
                Vector2[] chunkUVs;

                GenerateChunkVertices(cx, cz, chunkSize, out chunkVertices, out chunkUVs);
                // Use actual vertex counts
                int numVertsX = (Mathf.Min((cx + 1) * chunkSize, width) - cx * chunkSize) + 1;
                int numVertsZ = (Mathf.Min((cz + 1) * chunkSize, length) - cz * chunkSize) + 1;

                GenerateChunkTriangles(numVertsX,numVertsZ, out chunkTriangles);
                // Render mesh for this chunk
                RenderChunkMesh(chunk, chunkVertices, chunkTriangles, chunkUVs);

                chunks.Add(chunk);

            }
        }
        globalHeightMap.ApplyMap();

    }
    // Update is called once per frame
    void Update()
    {
        if (isDirty)
        {
            RebuildMesh();
            isDirty = false;
        }
    }



    public int getWidth() { return width; }
    public int getLength() { return length; }
    public float getNoiseScale() { return noiseScale; }
    public float getHeightMultiplier() { return heightMultiplier; }
    public float getOffsetX() { return offsetX; }
    public float getOffsetY() { return offsetY; }

    public void setWidth(int value) { width = value; RebuildMesh(); }
    public void setLength(int value) { length = value; RebuildMesh(); }
    public void setNoiseScale(float value) { noiseScale = value; RebuildMesh(); }
    public void setHeightMultiplier(float value) { heightMultiplier = value; RebuildMesh(); }
    public void setOffsetX(float value) { offsetX = value; RebuildMesh(); }
    public void setOffsetY(float value) { offsetY = value; RebuildMesh(); }
    float HybridFractalNoise(Vector2 pos)
    {
        float amplitude = 1.0f;
        float frequency = 1.0f;
        float weight = 1.0f;
        float res = (Mathf.PerlinNoise(pos.x * frequency, pos.y * frequency));
        float signal;
        for (int i = 1; i <= octaves; i++)
        {
            frequency *= lacunarity;
            amplitude *= gain;
            signal = (Mathf.PerlinNoise(pos.x * frequency, pos.y * frequency) + offset) * amplitude;
            signal *= Mathf.Clamp01(weight);
            res += signal;
            weight = signal;
        }
        return res;
    }


    void GenerateChunkVertices(int chunkX, int chunkZ, int chunkSize, out List<Vector3> chunkVertices, out Vector2[] chunkUVs)
    {
        int startX = chunkX * chunkSize;
        int startZ = chunkZ * chunkSize;
        int endX = Mathf.Min(startX + chunkSize, width);
        int endZ = Mathf.Min(startZ + chunkSize, length);

        int numVertsX = endX - startX + 1;
        int numVertsZ = endZ - startZ + 1;

        chunkVertices = new List<Vector3>();
        chunkUVs = new Vector2[numVertsX * numVertsZ];

        int uvIndex = 0;
        for (int i = 0; i < numVertsX; i++)
        {
            for (int j = 0; j < numVertsZ; j++)
            {
                int globalX = startX + i;
                int globalZ = startZ + j;
                float y = HybridFractalNoise(new Vector2(
                    (globalX + offsetX) * noiseScale,
                    (globalZ + offsetY) * noiseScale
                )) * heightMultiplier;

                float u = (float)globalX / width;
                float v = (float)globalZ / length;
                chunkUVs[uvIndex++] = new Vector2(u, v);
                globalHeightMap.SetHeightMapPixel(globalX, globalZ, y, heightMultiplier);
                chunkVertices.Add(new Vector3(i, y, j));
            }
        }
    }
    void GenerateChunkTriangles(int numVertsX, int numVertsZ, out List<int> chunkTriangles)
    {
        chunkTriangles = new List<int>();
        for (int i = 0; i < numVertsX - 1; i++)
        {
            for (int j = 0; j < numVertsZ - 1; j++)
            {
                int vertexIndex = i * numVertsZ + j;
                // First tri
                chunkTriangles.Add(vertexIndex);
                chunkTriangles.Add(vertexIndex + 1);
                chunkTriangles.Add(vertexIndex + numVertsZ);

                // Second tri
                chunkTriangles.Add(vertexIndex + 1);
                chunkTriangles.Add(vertexIndex + numVertsZ + 1);
                chunkTriangles.Add(vertexIndex + numVertsZ);
            }
        }
    }


    void DebugChunk(PlaneChunk chunk, Mesh mesh, List<Vector3> chunkVertices, List<int> chunkTriangles, int cx, int cz, int chunkSize)
    {
        // Counts
        Debug.Log($"[DEBUG] Chunk {cx},{cz} Verts={chunkVertices.Count} TriIndices={chunkTriangles.Count} Tris={chunkTriangles.Count / 3}");

        // Mesh bounds (local)
        Debug.Log($"[DEBUG] mesh.bounds center(local)={mesh.bounds.center} extents={mesh.bounds.extents}");

        // Mesh bounds in world space
        Vector3 worldCenter = chunk.chunkObject.transform.TransformPoint(mesh.bounds.center);
        Vector3 worldExtents = Vector3.Scale(mesh.bounds.extents, chunk.chunkObject.transform.lossyScale);
        Debug.Log($"[DEBUG] mesh world center={worldCenter} world extents={worldExtents}");

        // Log first few vertices in world space
        var verts = mesh.vertices;
        for (int i = 0; i < Mathf.Min(5, verts.Length); i++)
        {
            Vector3 worldV = chunk.chunkObject.transform.TransformPoint(verts[i]);
            Debug.Log($"[DEBUG] vertex[{i}] local={verts[i]} world={worldV}");
        }

        // Ensure object is active & scale ok
        Debug.Log($"[DEBUG] chunk active={chunk.chunkObject.activeInHierarchy} lossyScale={chunk.chunkObject.transform.lossyScale}");

        // Move the main camera to the plane center (temporary)
        if (Camera.main != null)
        {
            Camera.main.transform.position = worldCenter + new Vector3(0, Mathf.Max(10f, worldExtents.magnitude * 3f), -10f);
            Camera.main.transform.LookAt(worldCenter);
            Debug.Log("[DEBUG] Moved main camera to face chunk worldCenter.");
        }
    }

    void RenderChunkMesh(PlaneChunk chunk, List<Vector3> chunkVertices, List<int> chunkTriangles, Vector2[] chunkUVs)
    {
        if (chunk.chunkObject == null)
        {
            Debug.LogError("chunkObject is null!");
            return;
        }
        if (globalHeightMap == null || globalHeightMap.heightMap == null)
        {
            Debug.LogError("Global height map not initialized!");
            return;
        }
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(chunkVertices);
        mesh.SetTriangles(chunkTriangles, 0);
        mesh.SetUVs(0, chunkUVs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter meshFilter = chunk.chunkObject.AddComponent<MeshFilter>();
        meshFilter.mesh = mesh;

        MeshRenderer meshRenderer = chunk.chunkObject.AddComponent<MeshRenderer>();

        Shader shader = Shader.Find("Custom/HeightMapColor");
        if (shader == null)
        {
            Debug.LogError("Shader not found! Make sure the name matches the one inside the shader file.");
            return;
        }

        Material mat = new Material(shader);
        meshRenderer.material = mat;
        mat.SetTexture("_HeightMap", globalHeightMap.heightMap);

    }

}