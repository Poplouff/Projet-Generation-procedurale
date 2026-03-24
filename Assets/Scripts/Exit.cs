using UnityEngine;
using UnityEngine.Events;

public class Exit : MonoBehaviour
{
    void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Player")
        {
            Debug.Log("No you left.... But be back soon ");
            Application.Quit();
        }
    }
}
