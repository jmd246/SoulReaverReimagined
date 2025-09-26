
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public enum DrawMode { NoiseMap, ColorMap, Mesh };
    public DrawMode drawMode;

    [SerializeField]
    int mapWidth, mapHeight;
    [SerializeField]
    float noiseScale;

    public int octaves;
    [Range(0,1)]
    public float persistance;
    public float lacunarity;


    public int seed;
    public Vector2 offset;

    [SerializeField]
    public bool autoUpdate;

    public TerrainType[] regions;

    public void GenerateMap() { 
       float[,] noiseMap = NoiseGenerator.GenerateNoiseMap(mapWidth, mapHeight,seed,noiseScale,octaves,persistance,lacunarity,offset);
        Color[] colors = new Color[mapWidth * mapHeight];
        MapDisplay display = FindObjectOfType<MapDisplay>();

        //can be optimized with map key value pairs but this is fine for small maps
        for (int y = 0; y < mapHeight; y++) {
            for (int x = 0; x < mapWidth; x++) { 
               float currentHeight = noiseMap[x, y];
                for (int i = 0; i < regions.Length; i++) { 
                   if (currentHeight <= regions[i].height) { 
                      colors[y * mapWidth + x] = regions[i].color;
                      break;
                   }
                }
            }
        }
        if (drawMode == DrawMode.NoiseMap)
        {
            display.DrawTexture(TextureGenerator.TextureFromHeightMap(noiseMap));
        }
        else if(drawMode == DrawMode.ColorMap){
            display.DrawTexture(TextureGenerator.TextureFromColorMap(colors,mapWidth,mapHeight));

        }
        else if(drawMode == DrawMode.Mesh){
            display.DrawMesh(MeshGenerator.GenerateTerrainMesh(noiseMap), TextureGenerator.TextureFromColorMap(colors,mapWidth,mapHeight));

        }



    }

    private void OnValidate()
    {
        if(mapWidth < 1) mapWidth = 1;
        if(mapHeight < 1) mapHeight = 1;
        if(lacunarity < 1) lacunarity = 1;
        if(octaves < 0) octaves = 0;
    }


    [System.Serializable]
    public struct TerrainType {
        public string name;
        public float height;
        public Color color;
    }

}
