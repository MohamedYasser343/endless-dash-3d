using UnityEngine;

public class CollectableRotate : MonoBehaviour
{
    [SerializeField] int rotationSpeed = 1;

    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0, Space.World);
    }
}
