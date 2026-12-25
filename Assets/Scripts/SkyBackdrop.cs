using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class SkyBackdrop : MonoBehaviour
{
    [SerializeField] private Camera view;

    private void LateUpdate()
    {
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        if (view == null || sprite == null)
            return;

        float height = 2f * view.orthographicSize;
        Vector3 size = sprite.bounds.size;
        float scale = Mathf.Max(height / size.y, height * view.aspect / size.x);
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
