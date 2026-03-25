using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Creates a scrolling space background with multiple star layers for parallax depth.
/// Stars move from right to left, giving the illusion of flying through space.
/// </summary>
public class SpaceBackground : MonoBehaviour
{
    [Header("Star Layers")]
    public int farStarCount = 80;
    public int midStarCount = 40;
    public int nearStarCount = 20;

    [Header("Speed")]
    public float farStarSpeed = 1f;
    public float midStarSpeed = 2.5f;
    public float nearStarSpeed = 5f;

    [Header("Star Size")]
    public float farStarSize = 0.03f;
    public float midStarSize = 0.06f;
    public float nearStarSize = 0.1f;

    [Header("Colors")]
    public Color farStarColor = new Color(0.5f, 0.5f, 0.6f, 0.6f);
    public Color midStarColor = new Color(0.8f, 0.8f, 1f, 0.8f);
    public Color nearStarColor = new Color(1f, 1f, 1f, 1f);

    [Header("Occasional Colored Stars")]
    public bool enableColoredStars = true;
    public float coloredStarChance = 0.1f;

    private List<StarData> stars = new List<StarData>();
    private float screenLeft;
    private float screenRight;
    private float screenTop;
    private float screenBottom;
    private Material starMaterial;

    private struct StarData
    {
        public GameObject obj;
        public float speed;
        public float resetX;
    }

    private void Start()
    {
        CalculateScreenBounds();
        CreateStarMaterial();
        SpawnStarLayer(farStarCount, farStarSpeed, farStarSize, farStarColor, -5f, "FarStars");
        SpawnStarLayer(midStarCount, midStarSpeed, midStarSize, midStarColor, -4f, "MidStars");
        SpawnStarLayer(nearStarCount, nearStarSpeed, nearStarSize, nearStarColor, -3f, "NearStars");
    }

    private void CalculateScreenBounds()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float vertExtent = cam.orthographicSize;
        float horzExtent = vertExtent * Screen.width / Screen.height;

        screenLeft = cam.transform.position.x - horzExtent - 1f;
        screenRight = cam.transform.position.x + horzExtent + 1f;
        screenTop = cam.transform.position.y + vertExtent + 0.5f;
        screenBottom = cam.transform.position.y - vertExtent - 0.5f;
    }

    private void CreateStarMaterial()
    {
        // Use a simple unlit sprite material
        starMaterial = new Material(Shader.Find("Sprites/Default"));
    }

    private void SpawnStarLayer(int count, float speed, float size, Color baseColor, float zPos, string layerName)
    {
        GameObject layerParent = new GameObject(layerName);
        layerParent.transform.SetParent(transform);

        for (int i = 0; i < count; i++)
        {
            GameObject star = new GameObject("Star");
            star.transform.SetParent(layerParent.transform);

            SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite();
            sr.material = starMaterial;
            sr.sortingOrder = -100;

            // Determine color
            Color starColor = baseColor;
            if (enableColoredStars && Random.value < coloredStarChance)
            {
                // Occasional blue, yellow, or red tinted stars
                float r = Random.Range(0, 3);
                if (r < 1) starColor = new Color(0.6f, 0.7f, 1f, baseColor.a); // Blue
                else if (r < 2) starColor = new Color(1f, 1f, 0.6f, baseColor.a); // Yellow
                else starColor = new Color(1f, 0.6f, 0.5f, baseColor.a); // Red
            }
            sr.color = starColor;

            // Random size variation
            float sizeVariation = size * Random.Range(0.5f, 1.5f);
            star.transform.localScale = new Vector3(sizeVariation, sizeVariation, 1f);

            // Random starting position across the whole screen
            float x = Random.Range(screenLeft, screenRight);
            float y = Random.Range(screenBottom, screenTop);
            star.transform.position = new Vector3(x, y, zPos);

            // Add slight speed variation per star
            float actualSpeed = speed * Random.Range(0.8f, 1.2f);

            stars.Add(new StarData
            {
                obj = star,
                speed = actualSpeed,
                resetX = screenRight + Random.Range(0f, 2f)
            });
        }
    }

    private Sprite CreateCircleSprite()
    {
        // Create a small white circle texture for stars
        int texSize = 8;
        Texture2D tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float center = texSize / 2f;
        float radius = texSize / 2f;

        for (int x = 0; x < texSize; x++)
        {
            for (int y = 0; y < texSize; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist < radius)
                {
                    float alpha = 1f - (dist / radius);
                    alpha = alpha * alpha; // Soft falloff
                    tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f), texSize);
    }

    private void Update()
    {
        for (int i = 0; i < stars.Count; i++)
        {
            StarData star = stars[i];
            if (star.obj == null) continue;

            // Move star from right to left
            Vector3 pos = star.obj.transform.position;
            pos.x -= star.speed * Time.deltaTime;

            // If star goes off screen left, wrap to right
            if (pos.x < screenLeft)
            {
                pos.x = star.resetX;
                pos.y = Random.Range(screenBottom, screenTop);
            }

            star.obj.transform.position = pos;
        }
    }
}
