using UnityEngine;

public sealed class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float verticalOffset = 1.15f;

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.y = player.position.y + verticalOffset;
        transform.position = position;
    }
}
