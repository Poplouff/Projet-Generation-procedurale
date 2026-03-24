using UnityEngine;

public class CinemachineCamLink : MonoBehaviour
{
    public Transform mainCamera;

    void LateUpdate()
    {
        if (mainCamera == null) return;

        Vector3 camForward = mainCamera.forward;
        camForward.y = 0f; 
        camForward.Normalize();

        if (camForward.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(camForward);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
        }
    }
}
