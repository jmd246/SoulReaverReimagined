using System;
using UnityEngine;
[Serializable]
public class PlaneHeightMapper 
{
    
    public Texture2D heightMap;
    private Color[] pixels;
    
    public void SetupHeightMap(int width, int length) { 
       heightMap = new Texture2D(width + 1, length + 1);
       pixels = new Color[(width + 1) * (length + 1)];
    }

    public float GetHeightColor(float y,float heightMultiplier) {
        float normalizedHeight = Mathf.InverseLerp(0, heightMultiplier, y);
        Color c = new Color(normalizedHeight, normalizedHeight, normalizedHeight);

        return c.r; // Assuming grayscale, r, g, and b are the same
    }
    public void SetHeightMapPixel(int x, int z, float y, float heightMultiplier) {
        float normalizedHeight = Mathf.InverseLerp(0, heightMultiplier, y);
        Color c = new Color(normalizedHeight, normalizedHeight, normalizedHeight);
        int index = z * heightMap.width + x;
        pixels[index] = c;
    }
    public void ApplyMap() {
        heightMap.SetPixels(pixels);
        heightMap.Apply();
    }

}
