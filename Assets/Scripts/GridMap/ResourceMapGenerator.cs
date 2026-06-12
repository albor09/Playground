using System.Collections.Generic;
using System.Linq;
using UnityEngine;

class ResourceMapGenerator
{
    public ResourceMapGenerator(int seed, ResourceMapGeneratorConfig config = null)
    {
        this.seed = seed; this.config = config ?? _DefaultConfig();
    }

    private int seed;
    public int Seed { get => seed; set { seed = value; } }

    public ResourceMapGeneratorConfig config;

    private ResourceMapGeneratorConfig _DefaultConfig()
    {
        return new ResourceMapGeneratorConfig(
            Registry.Instance.GetAllResources().ToDictionary(x => x, x => new ResourceGeneratorConfig(1, 1, 3))
        );
    }



    public ResourceCell[,] Generate(int width, int height)
    {
        var grid = new ResourceCell[height, width];
        var rand = new System.Random(seed);

        int centerX = width / 2;
        int centerY = height / 2;

        foreach (var kvp in config.resourceGenerationConfig)
        {
            var resource = kvp.Key;
            var genConfig = kvp.Value;

            int patchSizeX = 8;
            int patchSizeY = 8;
            var resourcePatch = new ResourcePatchGenerator(seed).GenerateResourcePatch(patchSizeX, patchSizeY);

            for (int x = 0; x < patchSizeX; x++)
            {
                for (int y = 0; y < patchSizeY; y++)
                {
                    grid[centerY - patchSizeY / 2 + y, centerX - patchSizeX / 2 + x] = new ResourceCell(resource, genConfig.richness * resourcePatch[y, x]);
                }
            }
        }
        return grid;
    }
}

class ResourceMapGeneratorConfig
{

    public ResourceMapGeneratorConfig(Dictionary<ResourceConfig, ResourceGeneratorConfig> resourceGenerationConfig)
    {
        this.resourceGenerationConfig = resourceGenerationConfig;
    }

    public readonly Dictionary<ResourceConfig, ResourceGeneratorConfig> resourceGenerationConfig;
}

class ResourceGeneratorConfig
{
    public ResourceGeneratorConfig(float richness, int minPatches, int maxPatches)
    {
        this.richness = richness;
        this.minPatches = minPatches;
        this.maxPatches = maxPatches;

    }

    public readonly float richness;
    public readonly int minPatches;
    public readonly int maxPatches;
}


public class ResourcePatchGenerator
{
    private System.Random random;
    private FastNoiseLite noise; // Using FastNoiteLite (install via NuGet or include manually)

    public ResourcePatchGenerator(int seed)
    {
        random = new System.Random(seed);
        noise = new FastNoiseLite(seed);
        noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        noise.SetFrequency(0.1f);
    }

    /// <summary>
    /// Generates a resource patch with density values
    /// </summary>
    /// <param name="width">Map width in tiles</param>
    /// <param name="height">Map height in tiles</param>
    /// <returns>2D array of resource densities (0-1)</returns>
    public float[,] GenerateResourcePatch(int width, int height)
    {
        float[,] densityMap = new float[width, height];

        // Step 1: Random ellipse parameters
        int centerX = random.Next(width / 4, 3 * width / 4);
        int centerY = random.Next(height / 4, 3 * height / 4);
        float radiusX = random.Next(15, 45);
        float radiusY = random.Next(15, 45);
        float rotation = (float)(random.NextDouble() * Mathf.PI * 2);

        // Step 2: Perlin noise parameters for edge irregularity
        float edgeNoiseScale = 0.3f;
        float warpStrength = 0.25f;

        // Step 3: Calculate density for each tile
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float density = CalculateTileDensity(
                    x, y, centerX, centerY,
                    radiusX, radiusY, rotation,
                    edgeNoiseScale, warpStrength);

                densityMap[x, y] = Mathf.Clamp(density, 0f, 1f);
            }
        }

        return densityMap;
    }

    private float CalculateTileDensity(
        int x, int y,
        int centerX, int centerY,
        float radiusX, float radiusY,
        float rotation,
        float edgeNoiseScale,
        float warpStrength)
    {
        // Transform to ellipse-local coordinates
        float dx = x - centerX;
        float dy = y - centerY;

        float cos = (float)Mathf.Cos(rotation);
        float sin = (float)Mathf.Sin(rotation);

        float xRot = dx * cos + dy * sin;
        float yRot = -dx * sin + dy * cos;

        // Add radial warp using noise (makes edges irregular)
        float angle = (float)Mathf.Atan2(yRot, xRot);
        float radialNoise = GetNoiseValue(x * 0.15f, y * 0.15f) * warpStrength;

        float effectiveRadiusX = radiusX * (1 + radialNoise);
        float effectiveRadiusY = radiusY * (1 + radialNoise);

        // Normalized distance (1.0 = ellipse boundary)
        float normalizedDist = (float)Mathf.Sqrt(
            (xRot * xRot) / (effectiveRadiusX * effectiveRadiusX) +
            (yRot * yRot) / (effectiveRadiusY * effectiveRadiusY)
        );

        // Add edge noise for fractal boundary
        float edgeNoise = GetNoiseValue(x * edgeNoiseScale, y * edgeNoiseScale) * 0.2f;
        float finalDist = normalizedDist + edgeNoise;

        // Density falloff
        if (finalDist >= 1.0f)
            return 0f;

        // Smooth falloff from center (0) to edge (1)
        float t = finalDist; // 0 at center, 1 at edge

        // Cubic smoothstep falloff (more natural)
        float density = 1f - (3f * t * t - 2f * t * t);

        // Add center richness boost
        float centerBoost = 1f - Mathf.Min(1f, finalDist * 1.5f);
        density = density * (0.5f + centerBoost * 0.5f);

        // Per-tile random variation
        float variation = 0.8f + (float)random.NextDouble() * 0.6f;
        density *= variation;

        return density;
    }

    private float GetNoiseValue(float x, float y)
    {
        return noise.GetNoise(x, y);
    }

    /// <summary>
    /// Applies a threshold to convert density to actual ore amounts
    /// </summary>
    public int[,] ConvertToOreAmounts(float[,] densityMap, int maxOrePerTile, float minDensityThreshold = 0.05f)
    {
        int width = densityMap.GetLength(0);
        int height = densityMap.GetLength(1);
        int[,] oreAmounts = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (densityMap[x, y] > minDensityThreshold)
                {
                    // Exponential scaling - richer in center
                    float amount = densityMap[x, y] * maxOrePerTile;
                    amount = Mathf.Pow(amount, 1.2f); // Makes edges sharper
                    oreAmounts[x, y] = (int)amount;
                }
                else
                {
                    oreAmounts[x, y] = 0;
                }
            }
        }

        return oreAmounts;
    }
}

// FastNoiseLite implementation (simplified version - you'll need the full library)
// Install via: dotnet add package FastNoise2
// Or use this simplified Unity version:

#if UNITY_2017_1_OR_NEWER
public class FastNoiseLite
{
    private float frequency;
    private int seed;

    public FastNoiseLite(int seed)
    {
        this.seed = seed;
        this.frequency = 0.1f;
    }

    public void SetNoiseType(NoiseType type) { }
    public void SetFrequency(float freq) { frequency = freq; }

    public float GetNoise(float x, float y)
    {
        // Simplified Perlin-like noise using Unity's Mathf.PerlinNoise
        return (Mathf.PerlinNoise(x * frequency + seed, y * frequency + seed) - 0.5f) * 2f;
    }

    public enum NoiseType { OpenSimplex2 }
}
#endif