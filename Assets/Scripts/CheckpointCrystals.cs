using UnityEngine;

[DisallowMultipleComponent]
public class CheckpointCrystals : MonoBehaviour
{
    [SerializeField] private Sprite crystal;
    [SerializeField] private float height = 1.2f;
    [SerializeField, Min(0.01f)] private float size = 0.8f;

    private Transform[] markers;
    private Camera viewCamera;

    private void Start()
    {
        if (!crystal) return;

        markers = new Transform[transform.childCount];
        for (int i = 0; i < markers.Length; i++)
        {
            var marker = new GameObject("Checkpoint Crystal", typeof(SpriteRenderer));
            marker.layer = 2; // Ignore Raycast
            marker.transform.SetParent(transform.GetChild(i), false);
            marker.GetComponent<SpriteRenderer>().sprite = crystal;
            markers[i] = marker.transform;
        }
    }

    private void LateUpdate()
    {
        if (markers == null) return;
        if (!viewCamera || !viewCamera.isActiveAndEnabled) viewCamera = Camera.main;
        if (!viewCamera) return;

        foreach (Transform marker in markers)
        {
            if (!marker) continue;
            marker.localPosition = Vector3.up * height;
            marker.localScale = Vector3.one * size;
            marker.rotation = viewCamera.transform.rotation;
            if (!marker.gameObject.activeSelf) marker.gameObject.SetActive(true);
        }
    }

    private void OnDisable()
    {
        if (markers == null) return;
        foreach (Transform marker in markers)
            if (marker) marker.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (markers == null) return;
        foreach (Transform marker in markers)
            if (marker) Destroy(marker.gameObject);
    }
}
