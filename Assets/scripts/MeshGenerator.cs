using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MeshGenerator {

    public class MeshData
    {
        public Vector3[] vertices;
        //public Vector3[] normals;
        //public Vector3[] tangents;
        public Vector2[] uvs;
        public int[] triangles;


        int triangleIndex;

        public MeshData(int meshWidth, int meshHeight)
        {
            //vertex array  size width * height
            vertices = new Vector3[meshWidth * meshHeight];
            //uv array size width * height
            uvs = new Vector2[meshWidth * meshHeight];
            //triangle array size (width-1) * (height-1) * 6
            triangles = new int[(meshWidth - 1) * (meshHeight - 1) * 6];

        }

        public void AddTriangle(int a, int b, int c)
        {
            //add a triangle to the triangle array
            triangles[triangleIndex] = a;
            //add the other two vertices
            triangles[triangleIndex + 1] = b;
            //add the last vertex
            triangles[triangleIndex + 2] = c;
            //increment the triangle index by 3
            triangleIndex += 3;
        }
        public Mesh CreateMesh()
        {
            Mesh mesh = new Mesh();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uvs;
            mesh.RecalculateNormals();
            return mesh;
        }
    }




    public static MeshData GenerateTerrainMesh(float[,] heightMap)
    {
        //get width and height of heightmap
        int width = heightMap.GetLength(0);
        int height = heightMap.GetLength(1);

        //center the mesh around the origin from -1 to 1
        float topLeftX = (width - 1) / -2f;
        float topLeftZ = (height - 1) / 2f;



        //create mesh data
        MeshData meshData = new MeshData(width, height);

        int vertexIndex = 0;
        //traverse heightmap  with nested
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                //set vertex position in mesh data using heightmap value and height multiplier
                //height curve to adjust height
                meshData.vertices[vertexIndex] = new Vector3(topLeftX + x, heightMap[x, y], topLeftZ - y);

                //set uv mapping percentage of x and y to width and height
                meshData.uvs[vertexIndex] = new Vector2(x / (float)width, y / (float)height);

                //set triangles dont worry about right and bottom edges
                //i i+1 
                //i+width i+width+1
                //ignore right and bottom edges
                if (x < width - 1 && y < height - 1) {

                    meshData.AddTriangle(vertexIndex, vertexIndex + width + 1, vertexIndex + width);
                    meshData.AddTriangle(vertexIndex + width + 1, vertexIndex, vertexIndex + 1);
                }

                //increment vertex index       
                vertexIndex++;
            }
        }
        //uv mapping


        return meshData;
    }




}