using System;
using Random = UnityEngine.Random;
using UnityEngine;
using UnityEngine.UIElements;

public class RandomPlacement : MonoBehaviour
{
    [NonSerialized] public SpawnConfig config;

    public void PlacePlayer()
    {
        PlaceObject(config.player, 2, 1f);
    }

    public void PlaceCoal()
    {
        for (int i = 0; i < config.coalAmount; i++)
        {
            PlaceObject(config.coal, 1);
        }
    }

    public void PlaceMonster()
    {
        PlaceObject(config.monster, 4, 1f);
    }


    void PlaceObject(GameObject obj, int height, float offsetY = 0)
    {
        while (true)
        {
            int x = Random.Range(0, config.width);
            int y = Random.Range(0, config.length);

            if (config.availableSpawns[new Vector2Int(x, y)] && config.spawnHeightAvailable[new Vector2Int(x, y)] >= height)
            {
                Instantiate(obj, config.spawnPos[new Vector2Int(x, y)] + new Vector3(0, offsetY, 0), Quaternion.identity);
                break;
            }
        }
    }

    public void PlaceExit()
    {
        switch (Random.Range(0, 2))
        {
            case 0:
                RandomX();
                break;
            case 1:
                RandomY();
                break;
        }
    }

    void RandomX()
    {
        while (true)
        {
            int x = Random.Range(0, config.width);
            int y = Random.Range(0, 2);

            if (config.availableDoor[new Vector2Int(x, y * (config.length - 1))])
            {
                Instantiate(config.door, config.doorPos[new Vector2Int(x, y * (config.length - 1))], Quaternion.Euler(0 , 90, 0));
                break;
            }
        }
    }
    
    void RandomY()
    {
        while (true)
        {
            int x = Random.Range(0, 2);
            int y = Random.Range(0, config.length);

            if (config.availableDoor[new Vector2Int(x * (config.width - 1), y)])
            {
                Instantiate(config.door, config.doorPos[new Vector2Int(x * (config.width - 1), y)], Quaternion.identity);
                break;
            }
        }
    }
}
