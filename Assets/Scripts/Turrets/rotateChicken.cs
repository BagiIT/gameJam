using UnityEngine;

public class rotateChicken : MonoBehaviour
{
    public Transform chickens;
    public float rotationSpeed = 120f;

    void LateUpdate()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
