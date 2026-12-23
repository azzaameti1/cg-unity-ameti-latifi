using UnityEngine;

// Generates a cloud texture from Perlin noise and scrolls it by animating the UV offset.
[RequireComponent(typeof(Renderer))]
public class CloudLayer : MonoBehaviour
{
    [SerializeField] private int width = 256;
    [SerializeField] private int height = 128;
    [SerializeField] private float noiseScale = 2.5f;
    [SerializeField] private Vector2 tiling = new Vector2(2f, 1f);   // pattern repeats twice around the planet
    [SerializeField] private float scrollSpeed = 0.01f;

    private Material material;
    private float offset;

    private void Start()
    {
        material = GetComponent<Renderer>().material;
        material.SetTexture("_BaseMap", BuildTexture());
        material.SetTextureScale("_BaseMap", tiling);
    }

    private void Update()
    {
        // Animated UV: slide the texture sideways over time
        offset = Mathf.Repeat(offset + scrollSpeed * Time.deltaTime, 1f);
        material.SetTextureOffset("_BaseMap", new Vector2(offset, 0f));
    }

    private Texture2D BuildTexture()
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, true);  // true = with mipmaps
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Trilinear;

        for (int y = 0; y < height; y++)
        {
            float polar = (y / (float)(height - 1)) * Mathf.PI;

            for (int x = 0; x < width; x++)
            {
                float azimuth = (x / (float)width) * 2f * Mathf.PI;

                // Sample noise at a point on a sphere, so the left and right edges match.
                // y is multiplied by 2 so the clouds do not look stretched.
                Vector3 p = new Vector3(
                    Mathf.Sin(polar) * Mathf.Cos(azimuth),
                    Mathf.Cos(polar) * 2f,
                    Mathf.Sin(polar) * Mathf.Sin(azimuth)) * noiseScale;

                float alpha = Mathf.InverseLerp(0.45f, 0.65f, FractalNoise(p));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return texture;
    }

    // Adds 4 layers (octaves): each has finer detail and half the strength
    private static float FractalNoise(Vector3 p)
    {
        float sum = 0f, strength = 0.5f, total = 0f;
        for (int i = 0; i < 4; i++)
        {
            Vector3 q = p + Vector3.one * 20f;
            float n = (Mathf.PerlinNoise(q.x, q.y) + Mathf.PerlinNoise(q.y, q.z) + Mathf.PerlinNoise(q.z, q.x)) / 3f;
            sum += n * strength;
            total += strength;
            strength *= 0.5f;
            p *= 2f;
        }
        return sum / total;
    }
}