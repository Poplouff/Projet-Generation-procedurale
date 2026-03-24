using UnityEngine;

public class Kill : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("u ded");
            Application.Quit();
        }
    }
}
