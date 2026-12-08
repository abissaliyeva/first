using UnityEngine;

[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class CameraFit : MonoBehaviour
{
    [Header("Level width that always fits the screen width (world units)")]
    [Tooltip("The level walls are ~7.1 apart, spawn and exit are ~5.2 apart. " +
             "6.5 keeps everything visible and the walls just outside the screen.")]
    [SerializeField] private float visibleWidth = 6.5f;

    [Header("Safety for ultra-wide screens")]
    [Tooltip("Never show less height than this (world units). On screens wider than about 2.6:1 " +
             "the camera stops zooming in and shows a little more width instead.")]
    [SerializeField] private float minVisibleHeight = 2.5f;

    [SerializeField] private float planeZ = 0f; 

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        Fit();
        Debug.Log("[CameraFit] running on '" + name + "', aspect " + cam.aspect.ToString("0.00") +
                  ", camera z " + transform.position.z.ToString("0.00"));
    }

    private void LateUpdate()
    {
        Fit();
    }

    public void Fit()
    {
        if (cam == null) cam = GetComponent<Camera>();

        if (cam.orthographic)
        {
            float size = Mathf.Max(visibleWidth * 0.5f / cam.aspect, minVisibleHeight * 0.5f);
            cam.orthographicSize = size;
            return;
        }

        float tan = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);

        float distForWidth = visibleWidth / (2f * tan * cam.aspect);
        float distForMinHeight = minVisibleHeight / (2f * tan);
        float dist = Mathf.Max(distForWidth, distForMinHeight);

        Vector3 p = transform.position;
        p.z = planeZ - dist;
        transform.position = p;
    }
}