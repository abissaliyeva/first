using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public class BackgroundFill : MonoBehaviour
{
    [Tooltip("Extra size so screen shake never shows an edge.")]
    [SerializeField] private float margin = 1.1f;

    private SpriteRenderer sr;
    private Camera cam;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null || sr.sprite == null) return;

        Vector3 camPos = cam.transform.position;

        float viewH;
        if (cam.orthographic)
        {
            viewH = cam.orthographicSize * 2f;
        }
        else
        {
            float dist = Mathf.Abs(transform.position.z - camPos.z);
            viewH = 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        }
        float viewW = viewH * cam.aspect;

        Vector2 size = sr.sprite.bounds.size;
        float k = Mathf.Max(viewW / size.x, viewH / size.y) * margin;

        Vector3 ps = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.localScale = new Vector3(k / ps.x, k / ps.y, 1f);

        transform.position = new Vector3(camPos.x, camPos.y, transform.position.z);
    }
}