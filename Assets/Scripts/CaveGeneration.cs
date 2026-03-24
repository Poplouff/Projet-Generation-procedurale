using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System;
using Unity.AI.Navigation;

public class CaveGeneration : MonoBehaviour
{
    [NonSerialized] public RandomPlacement randomPlacement = new();
    public SpawnConfig config;
    
    [Header("Cave Size")]
    [SerializeField] public int width = 100;
    [SerializeField] public int length = 100;

    [Header("Roof Noise Parameters")]
    public FastNoiseLite.NoiseType noiseType = FastNoiseLite.NoiseType.OpenSimplex2;
    [Range(0f, 1f)] public float frequency = 0.04f;
    [Range(0f, 1f)] public float amplitude = 0.981f;

    [Header("Roof Fractal Parameters")]
    public FastNoiseLite.FractalType fractalType = FastNoiseLite.FractalType.None;
    [Range(1, 10)] public int octaves = 2;
    [Range(0f, 5f)] public float lacunarity = 1.2f;
    [Range(0f, 1f)] public float persistence = 0.5f;

    [Header("Floor Noise Parameters")]
    public FastNoiseLite.NoiseType floornoiseType = FastNoiseLite.NoiseType.OpenSimplex2;
    [Range(0f, 1f)] public float floorfrequency = 0.04f;
    [Range(0f, 1f)] public float flooramplitude = 0.981f;

    [Header("Floor Fractal Parameters")]
    public FastNoiseLite.FractalType floorfractalType = FastNoiseLite.FractalType.None;
    [Range(1, 10)] public int flooroctaves = 2;
    [Range(0f, 5f)] public float floorlacunarity = 1.2f;
    [Range(0f, 1f)] public float floorpersistence = 0.5f;

    [Header("Others")]
    [Range(0, 20), Tooltip("Brings the roof and floor closer to each other")] public int offset = 0;
    [SerializeField] public bool random = true;
    [SerializeField] public Material mat;

    Mesh mesh;
    GameObject cave;
    public float targetTime = 10.0f;
    public float counter;

    FastNoiseLite noiseRoof;
    FastNoiseLite noiseFloor;

    void Start()
    {
        counter = targetTime;
        SetNoise();
        CreateCave();

        config.width = width;
        config.length = length;
        randomPlacement.config = config;
        randomPlacement.PlacePlayer();
        randomPlacement.PlaceCoal();
        randomPlacement.PlaceMonster();
        randomPlacement.PlaceExit();
    }

    void Update()
    {
        counter -= Time.deltaTime;

        if (counter <= 0.0f)
        {
            randomPlacement.PlaceMonster();
            counter = targetTime;
        }
    }
    
    void SetNoise()
    {
        int seed = UnityEngine.Random.Range(0, 10000);

        noiseRoof = new FastNoiseLite();
        if (random)
            noiseRoof.SetSeed(seed);

        noiseRoof.SetNoiseType(noiseType);
        noiseRoof.SetFrequency(frequency);
        noiseRoof.SetDomainWarpAmp(amplitude);

        noiseRoof.SetFractalType(fractalType);
        noiseRoof.SetFractalOctaves(octaves);
        noiseRoof.SetFractalLacunarity(lacunarity);
        noiseRoof.SetFractalGain(persistence);

        noiseFloor = new FastNoiseLite();
        if (random)
            noiseFloor.SetSeed(seed);

        noiseFloor.SetNoiseType(floornoiseType);
        noiseFloor.SetFrequency(floorfrequency);
        noiseFloor.SetDomainWarpAmp(flooramplitude);

        noiseFloor.SetFractalType(floorfractalType);
        noiseFloor.SetFractalOctaves(flooroctaves);
        noiseFloor.SetFractalLacunarity(floorlacunarity);
        noiseFloor.SetFractalGain(floorpersistence);
    }

    void CreateCave()
    {
        mesh = new Mesh();
        mesh.name = "cave";
        mesh.indexFormat = IndexFormat.UInt32;
        cave = new GameObject("cave", typeof(MeshRenderer), typeof(MeshFilter));

        cave.GetComponent<MeshFilter>().mesh = mesh;
        cave.GetComponent<MeshRenderer>().material = mat;

        mesh.Clear();
        mesh.vertices = SetVertices();
        mesh.triangles = SetTriangles(mesh.vertices.Length);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();

        MeshCollider collider = cave.AddComponent<MeshCollider>();
        collider.sharedMesh = mesh;

        cave.transform.position = new Vector3(0 - width / 2, cave.transform.position.y, 0 - length / 2);
        cave.AddComponent<NavMeshSurface>().BuildNavMesh();
    }

    Vector3[] SetVertices()
    {
        List<Vector3> floorVertices = new List<Vector3>();
        List<Vector3> roofVertices = new List<Vector3>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < length; y++)
            {
                float floorHeight = -(noiseFloor.GetNoise(x, y) + 1f) * 10f + (int)Math.Floor((float)offset / 2);
                float roofHeight = (noiseRoof.GetNoise(x, y) + 1f) * 10f - (int)Math.Ceiling((float)offset / 2);

                if (y == length - 1
                    || y == 0
                    || x == width - 1
                    || x == 0)
                {
                    float joinedHeight = (floorHeight + roofHeight) / 2f;

                    floorVertices.Add(new Vector3(x, joinedHeight, y));
                    roofVertices.Add(new Vector3(x, joinedHeight, y));

                    config.availableSpawns.Add(new Vector2Int(x, y), false);
                    if (!(roofHeight - floorHeight <= 3))
                    {
                        config.availableDoor.Add(new Vector2Int(x, y), true);
                        config.doorPos.Add(new Vector2Int(x, y), new Vector3(x - width / 2, floorHeight, y - length / 2));
                    }
                    else
                        config.availableDoor.Add(new Vector2Int(x, y), false);
                }
                else if (roofHeight - floorHeight <= 3)
                {
                    float joinedHeight = (floorHeight + roofHeight) / 2f;

                    floorVertices.Add(new Vector3(x, joinedHeight, y));
                    roofVertices.Add(new Vector3(x, joinedHeight, y));

                    config.availableSpawns.Add(new Vector2Int(x, y), false);
                }
                else
                {
                    floorVertices.Add(new Vector3(x, floorHeight, y));
                    roofVertices.Add(new Vector3(x, roofHeight, y));

                    config.availableSpawns.Add(new Vector2Int(x, y), true);
                    config.spawnPos.Add(new Vector2Int(x, y), new Vector3(x - width / 2, floorHeight, y - length / 2));
                    config.spawnHeightAvailable.Add(new Vector2Int(x, y), (int)(roofHeight - floorHeight));
                }
            }
        }
        
        List<Vector3> combinedVertices = new List<Vector3>();
        combinedVertices.AddRange(floorVertices);
        combinedVertices.AddRange(roofVertices);

        return combinedVertices.ToArray();
    }
    
    int[] SetTriangles(int vertexCount)
    {
        List<int> floorTriangles = new List<int>();
        List<int> roofTriangles = new List<int>();

        for (int x = 0; x < width - 1; x++)
        {
            for (int y = 0; y < length - 1; y++)
            {
                int idx = x * length + y;

                floorTriangles.Add(idx);
                floorTriangles.Add(idx + 1);
                floorTriangles.Add(idx + length);

                floorTriangles.Add(idx + 1);
                floorTriangles.Add(idx + length + 1);
                floorTriangles.Add(idx + length);

                roofTriangles.Add(idx);
                roofTriangles.Add(idx + length);
                roofTriangles.Add(idx + 1);

                roofTriangles.Add(idx + 1);
                roofTriangles.Add(idx + length);
                roofTriangles.Add(idx + length + 1);
            }
        }

        List<int> combinedTriangles = new List<int>();
        combinedTriangles.AddRange(floorTriangles);

        int vertexOffset = vertexCount / 2;
        for (int i = 0; i < roofTriangles.Count; i++)
        {
            combinedTriangles.Add(roofTriangles[i] + vertexOffset);
        }

        return combinedTriangles.ToArray();
    }
}