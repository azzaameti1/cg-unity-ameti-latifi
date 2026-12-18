using UnityEngine;

// Builds a lumpy asteroid mesh from code (vertices, triangles, UVs, normals).
[RequireComponent(typeof(MeshFilter))]
public class ProceduralAsteroid : MonoBehaviour
{
    [SerializeField] private int longitudeSegments = 32;
    [SerializeField] private int latitudeSegments = 16;
    [SerializeField] private float radius = 1f;
    [SerializeField] private float noiseStrength = 0.3f;
    [SerializeField] private float noiseScale = 1.5f;
    [SerializeField] private int seed = 1;

    private void Start()
    {
        GetComponent<MeshFilter>().mesh = BuildMesh();
    }

    private Mesh BuildMesh()
    {
        // One extra column: the first and last column sit at the same place
        // but need different UVs (0 and 1), so the seam is duplicated.
        int columns = longitudeSegments + 1;
        int rows = latitudeSegments + 1;

        Vector3[] vertices = new Vector3[columns * rows];
        Vector2[] uvs = new Vector2[columns * rows];
        Vector3 offset = new Vector3(seed * 17.3f + 10f, seed * 7.1f + 10f, seed * 3.7f + 10f);

        // 1. VERTICES and UVs
        for (int lat = 0; lat < rows; lat++)
        {
            float v = lat / (float)latitudeSegments;      // 0 at top pole, 1 at bottom pole
            float polarAngle = v * Mathf.PI;

            for (int lon = 0; lon < columns; lon++)
            {
                float u = lon / (float)longitudeSegments; // 0 to 1 around the sphere
                float azimuth = u * 2f * Mathf.PI;

                // Direction of this point on a perfect sphere (length 1)
                Vector3 direction = new Vector3(
                    Mathf.Sin(polarAngle) * Mathf.Cos(azimuth),
                    Mathf.Cos(polarAngle),
                    Mathf.Sin(polarAngle) * Mathf.Sin(azimuth));

                // Noise value from 0 to 1, then used to push the point in or out
                float n = Noise3D(direction * noiseScale + offset);
                float r = radius * (1f + (n - 0.5f) * 2f * noiseStrength);

                int index = lat * columns + lon;
                vertices[index] = direction * r;
                uvs[index] = new Vector2(u, 1f - v);
            }
        }

        // 2. TRIANGLES: every grid square is split into two triangles.
        // Unity treats clockwise triangles (seen from outside) as the front.
        int[] triangles = new int[longitudeSegments * latitudeSegments * 6];
        int t = 0;
        for (int lat = 0; lat < latitudeSegments; lat++)
        {
            for (int lon = 0; lon < longitudeSegments; lon++)
            {
                int a = lat * columns + lon;   // top left
                int b = a + 1;                 // top right
                int c = a + columns;           // bottom left
                int d = c + 1;                 // bottom right

                triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;
            }
        }

        // 3. Build the mesh object
        Mesh mesh = new Mesh();
        mesh.name = "Procedural Asteroid";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();   // 4. NORMALS: used by lighting
        mesh.RecalculateBounds();
        return mesh;
    }

    // Unity only has 2D Perlin noise, so we average three 2D samples to fake 3D noise.
    private static float Noise3D(Vector3 p)
    {
        float xy = Mathf.PerlinNoise(p.x, p.y);
        float yz = Mathf.PerlinNoise(p.y, p.z);
        float zx = Mathf.PerlinNoise(p.z, p.x);
        return (xy + yz + zx) / 3f;
    }
}