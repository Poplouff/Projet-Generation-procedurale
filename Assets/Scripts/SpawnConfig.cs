using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnConfig", menuName = "Placement/Config")]
public class SpawnConfig : ScriptableObject
{
    [NonSerialized] public Dictionary<Vector2Int, bool> availableSpawns = new();
    [NonSerialized] public Dictionary<Vector2Int, Vector3> spawnPos = new();
    [NonSerialized] public Dictionary<Vector2Int, int> spawnHeightAvailable = new();
    [NonSerialized] public Dictionary<Vector2Int, bool> availableDoor = new();
    [NonSerialized] public Dictionary<Vector2Int, Vector3> doorPos = new();

    [NonSerialized] public int width = 100;
    [NonSerialized] public int length = 100;

    [SerializeField] public GameObject player;
    [SerializeField] public GameObject coal;
    [SerializeField] public GameObject door;
    [SerializeField] public GameObject monster;
    [SerializeField] public int coalAmount = 10;
}
