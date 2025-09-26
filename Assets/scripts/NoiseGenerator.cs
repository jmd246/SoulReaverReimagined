
using UnityEngine;

public static class NoiseGenerator
{
    public static float[,] GenerateNoiseMap(int mapWidth, int mapHeight,int seed,float scale,int octaves, float persistence, float lacunarity,Vector2 offset) { 
       float[,] noiseMap = new float[mapWidth, mapHeight];

        System.Random prng = new System.Random(seed);
        Vector2[] octaveOffsets = new Vector2[octaves];
        for (int i = 0; i < octaves; i++) { 
           float offsetX = prng.Next(-100000, 100000) + offset.x;
           float offsetY = prng.Next(-100000, 100000) + offset.y;
           octaveOffsets[i] = new Vector2(offsetX, offsetY);
        }

        if (scale <= 0) { 
           scale = 0.0001f;
        }


        float maxNoiseHeight = float.MinValue;
        float minNoiseHeight = float.MaxValue;

        float halfWidth = mapWidth / 2f;
        float halfHeight = mapHeight / 2f;


        for (int i = 0; i < mapHeight; i++) {
            for (int j = 0; j < mapWidth; j++) {

                float amplitude = 1;
                float freq = 1;
                float noiseHeight = 0;

                for (int k = 0; k < octaves; k++)
                {
                    //figure out where to sample later
                    //higer freq further apart the samples will be causing more variation in height
                    float sampleX = (j - halfWidth) / scale * freq + octaveOffsets[k].x;
                    float sampleY = (i - halfHeight) / scale * freq + octaveOffsets[k].y;

                    //so the perlin noise function returns a value between -1 and 1
                    float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2  - 1;
                    
                    noiseHeight += perlinValue* amplitude ;

                    //decrease amplitude and increase frequency
                    amplitude *= persistence;
                    freq *= lacunarity;
                }

                if (noiseHeight > maxNoiseHeight) { 
                   maxNoiseHeight = noiseHeight;
                }
                else if (noiseHeight < minNoiseHeight) { 
                   minNoiseHeight = noiseHeight;
                }

                noiseMap[j, i] = noiseHeight;

            }
        }
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                //`normalize the noise map values between 0 and 1 based on min and max noise height
                //returns how far a value is between min and max
                noiseMap[x, y] = Mathf.InverseLerp(minNoiseHeight, maxNoiseHeight, noiseMap[x, y]);
            }
        }
        return noiseMap;
    }
   
}
