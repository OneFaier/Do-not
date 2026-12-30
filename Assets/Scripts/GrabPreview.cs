using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
public class GrabPreview : MonoBehaviour
{
    [Header("Activation du feedback")]
    [SerializeField] private bool showGrabPreview = true;

    [Header("Références")]
    [SerializeField] private PlayerClimbingControler climbingController;

    [Tooltip(
        "Mesh Filter de l'objet sphérique qui représente une main. " +
        "La prévisualisation reprend son modèle et sa taille.")]
    [SerializeField] private MeshFilter handMeshReference;

    [Tooltip("Matériau transparent utilisé pour la prévisualisation.")]
    [SerializeField] private Material previewMaterial;

    private GameObject previewObject;
    private MeshFilter previewMesh;
    private MeshRenderer previewRenderer;

    private void Awake()
    {
        if (!climbingController)
            climbingController = GetComponent<PlayerClimbingControler>();
    }

    private void LateUpdate()
    {
        if (!showGrabPreview
            || !climbingController
            || !handMeshReference
            || !handMeshReference.sharedMesh
            || !previewMaterial)
        {
            HidePreview();
            return;
        }

        if (!climbingController.TryGetGrabPreviewPoint(
            out Vector3 grabPoint))
        {
            HidePreview();
            return;
        }

        EnsurePreviewCreated();

        // Reprend uniquement le modèle visuel de la main.
        previewMesh.sharedMesh =
            handMeshReference.sharedMesh;

        previewRenderer.sharedMaterial =
            previewMaterial;

        Transform handTransform =
            handMeshReference.transform;

        // Même position que celle utilisée pour la vraie main.
        // Aucun décalage selon la normale du mur.
        previewObject.transform.SetPositionAndRotation(
            grabPoint,
            handTransform.rotation);

        // L'objet de prévisualisation n'a pas de parent :
        // sa taille reprend donc l'échelle mondiale de la main.
        previewObject.transform.localScale =
            handTransform.lossyScale;

        previewObject.SetActive(true);
    }

    private void EnsurePreviewCreated()
    {
        if (previewObject)
            return;

        previewObject = new GameObject("Grab Preview Visual");

        // Layer intégré Ignore Raycast.
        previewObject.layer = 2;

        previewMesh =
            previewObject.AddComponent<MeshFilter>();

        previewRenderer =
            previewObject.AddComponent<MeshRenderer>();

        previewRenderer.shadowCastingMode =
            ShadowCastingMode.Off;

        previewRenderer.receiveShadows = false;

        // Aucun Collider ni script de gameplay n'est ajouté.
    }

    private void HidePreview()
    {
        if (previewObject)
            previewObject.SetActive(false);
    }

    private void OnDisable()
    {
        HidePreview();
    }

    private void OnDestroy()
    {
        if (previewObject)
            Destroy(previewObject);
    }
}
