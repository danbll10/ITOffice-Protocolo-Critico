using UnityEngine;

/// <summary>Small runtime sprite factory used for decorative UI and office props.</summary>
public static class RuntimeSprite
{
    private static Sprite white;
    private static Sprite rounded;
    private static Sprite circle;

    public static Sprite White
    {
        get
        {
            if (white != null) return white;
            white = CreateSolidTextureSprite(16, 16, false);
            return white;
        }
    }

    public static Sprite Rounded
    {
        get
        {
            if (rounded != null) return rounded;
            rounded = CreateRoundedSprite(64, 64, 12);
            return rounded;
        }
    }

    public static Sprite Circle
    {
        get
        {
            if (circle != null) return circle;
            circle = CreateRoundedSprite(64, 64, 32);
            return circle;
        }
    }

    public static Sprite FromResource(string resourcePath, float pixelsPerUnit)
    {
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogError("No se encontró el recurso de imagen: " + resourcePath);
            return White;
        }
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
    }

    private static Sprite CreateSolidTextureSprite(int width, int height, bool roundedCorners)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), width);
    }

    private static Sprite CreateRoundedSprite(int width, int height, float radius)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color[width * height];
        float cx = width * 0.5f;
        float cy = height * 0.5f;
        float halfX = width * 0.5f - radius;
        float halfY = height * 0.5f - radius;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - cx) - halfX, 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - cy) - halfY, 0f);
                bool inside = dx * dx + dy * dy <= radius * radius;
                pixels[y * width + x] = inside ? Color.white : new Color(1f, 1f, 1f, 0f);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), width);
    }
}
