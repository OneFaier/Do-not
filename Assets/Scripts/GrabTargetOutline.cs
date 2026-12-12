using UnityEngine;

[RequireComponent(typeof(PlayerClimbingControler))]
public class GrabTargetOutline : MonoBehaviour
{
    [Header("Apparence de l'outline en jeu")]
    [SerializeField] private Color outlineColor = new Color(0.2f, 1f, 0.4f, 1f);
    [SerializeField] private float lineWidth = 0.03f;
    [SerializeField] private Material lineMaterial;

    private PlayerClimbingControler climbingControler;
    private LineRenderer lineRenderer;
    private GameObject currentTarget;

    private void Awake()
    {
        climbingControler = GetComponent<PlayerClimbingControler>();
        SetupLineRenderer();
    }

    private void SetupLineRenderer()
    {
        GameObject lineObj = new GameObject("GrabTargetOutlineRenderer");
        lineObj.transform.SetParent(transform);
        lineObj.transform.localPosition = Vector3.zero;
        lineObj.transform.localRotation = Quaternion.identity;

        lineRenderer = lineObj.AddComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = outlineColor;
        lineRenderer.endColor = outlineColor;
        lineRenderer.positionCount = 0;

        if (lineMaterial == null)
        {
            Shader unlitShader = Shader.Find("Sprites/Default");
            if (unlitShader != null)
                lineMaterial = new Material(unlitShader);
        }

        if (lineMaterial != null)
            lineRenderer.sharedMaterial = lineMaterial;
    }

    private void LateUpdate()
    {
        if (lineRenderer == null) return;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = outlineColor;
        lineRenderer.endColor = outlineColor;

        if (climbingControler == null || !climbingControler.TryGetOutlinedTarget(out GameObject target, out _) || target == null)
        {
            currentTarget = null;
            lineRenderer.positionCount = 0;
            return;
        }

        currentTarget = target;
        UpdateOutlinePositions(currentTarget);
    }

    private void UpdateOutlinePositions(GameObject target)
    {
        Vector3[] cornersWorld;

        if (target.TryGetComponent<MeshFilter>(out MeshFilter meshFilter) && meshFilter.sharedMesh != null)
        {
            cornersWorld = GetTransformedCorners(target.transform, meshFilter.sharedMesh.bounds);
        }
        else if (target.TryGetComponent<BoxCollider>(out BoxCollider boxCollider))
        {
            Bounds localBox = new Bounds(boxCollider.center, boxCollider.size);
            cornersWorld = GetTransformedCorners(target.transform, localBox);
        }
        else if (target.TryGetComponent<Collider>(out Collider col))
        {
            cornersWorld = GetWorldBoundsCorners(col.bounds);
        }
        else if (target.TryGetComponent<Renderer>(out Renderer rend))
        {
            cornersWorld = GetWorldBoundsCorners(rend.bounds);
        }
        else
        {
            Renderer childRend = target.GetComponentInChildren<Renderer>();
            if (childRend == null)
            {
                lineRenderer.positionCount = 0;
                return;
            }
            cornersWorld = GetWorldBoundsCorners(childRend.bounds);
        }

        // 8 sommets -> 16 points pour tracer les 12 arêtes d'un cube en un seul ruban continu
        // p000(0), p100(1), p110(2), p010(3), p001(4), p101(5), p111(6), p011(7)
        Vector3[] path = new Vector3[]
        {
            cornersWorld[0], cornersWorld[1], cornersWorld[2], cornersWorld[3], cornersWorld[0], // Face avant
            cornersWorld[4], cornersWorld[5], cornersWorld[6], cornersWorld[7], cornersWorld[4], // Face arrière
            cornersWorld[5], cornersWorld[1], // Liaison droite bas
            cornersWorld[2], cornersWorld[6], // Liaison droite haut
            cornersWorld[7], cornersWorld[3]  // Liaison gauche haut
        };

        lineRenderer.positionCount = path.Length;
        lineRenderer.SetPositions(path);
    }

    private Vector3[] GetTransformedCorners(Transform t, Bounds b)
    {
        Vector3 c = b.center;
        Vector3 e = b.extents;

        return new Vector3[]
        {
            t.TransformPoint(c + new Vector3(-e.x, -e.y, -e.z)), // 0
            t.TransformPoint(c + new Vector3( e.x, -e.y, -e.z)), // 1
            t.TransformPoint(c + new Vector3( e.x,  e.y, -e.z)), // 2
            t.TransformPoint(c + new Vector3(-e.x,  e.y, -e.z)), // 3
            t.TransformPoint(c + new Vector3(-e.x, -e.y,  e.z)), // 4
            t.TransformPoint(c + new Vector3( e.x, -e.y,  e.z)), // 5
            t.TransformPoint(c + new Vector3( e.x,  e.y,  e.z)), // 6
            t.TransformPoint(c + new Vector3(-e.x,  e.y,  e.z))  // 7
        };
    }

    private Vector3[] GetWorldBoundsCorners(Bounds b)
    {
        Vector3 c = b.center;
        Vector3 e = b.extents;

        return new Vector3[]
        {
            c + new Vector3(-e.x, -e.y, -e.z), // 0
            c + new Vector3( e.x, -e.y, -e.z), // 1
            c + new Vector3( e.x,  e.y, -e.z), // 2
            c + new Vector3(-e.x,  e.y, -e.z), // 3
            c + new Vector3(-e.x, -e.y,  e.z), // 4
            c + new Vector3( e.x, -e.y,  e.z), // 5
            c + new Vector3( e.x,  e.y,  e.z), // 6
            c + new Vector3(-e.x,  e.y,  e.z)  // 7
        };
    }
}