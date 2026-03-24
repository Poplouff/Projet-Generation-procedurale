using UnityEngine;
using UnityEngine.AI;

public class PathFinding : MonoBehaviour
{
    private GameObject _player;
    private Vector3 _oldPos;

    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        GetComponent<NavMeshAgent>().destination = _player.transform.position;
    }

    void Update()
    {
        GetComponent<NavMeshAgent>().destination = _player.transform.position;
    }
}
