using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Attaché uniquement aux points de reprise du tutoriel.
public sealed class PlaygroundTutorial : MonoBehaviour
{
    [SerializeField] private PlayerClimbingControler player;
    [SerializeField] private Canvas hud;
    [SerializeField] private TMP_FontAsset font;
    [Tooltip("Plateformes dans l'ordre du parcours.")]
    [SerializeField] private BoxCollider[] landings;
    [Tooltip("Points de reprise placés sous les plateformes, dans le même ordre.")]
    [SerializeField] private Transform[] checkpoints;

    private Rigidbody body;
    private PlayerMovement movement;
    private TextMeshProUGUI hint;
    private int stage;

    [SerializeField, TextArea(2, 3)] private string[] instructions =
    {
        "Vise le mur blanc. Maintiens le clic gauche ou droit pour accrocher la main correspondante.\nMaintiens Maj gauche pour te hisser et alterne les mains. Au sommet, appuie sur Espace.",
        "Accroche la dalle de droite et hisse-toi avec Maj gauche.\nRegarde la dalle opposée et appuie sur Espace pour faire un vault. Accroche-toi en vol.",
        "Suis les prises vers la droite. Au bout, hisse-toi avec Maj gauche.\nAppuie sur Espace pour atteindre la prise du dessus, puis repars vers la gauche.",
        "Accroche la barre en maintenant un clic.\nRegarde la plateforme et appuie sur Espace. Un simple vault suffit.",
        "Saute vers la première barre et maintiens la flèche haut pour te balancer.\nAppuie sur Espace quand tu remontes vers la barre suivante. Garde ton élan pour le dernier saut.",
        "Bravo, tu as terminé le tutoriel !\nAppuie sur R pour recommencer."
    };

    private void Awake()
    {
        // CheckpointCrystals lit les enfants de TP_Points dans Start.
        if (checkpoints == null || checkpoints.Length != landings?.Length) return;
        foreach (Transform point in checkpoints)
            if (point) point.SetParent(transform, true);
    }

    private void Start()
    {
        if (!player || !hud || !font || landings == null || landings.Length != instructions.Length ||
            transform.childCount != landings.Length)
        {
            Debug.LogError("Vérifie les références et les six paliers du tutoriel.", this);
            enabled = false;
            return;
        }
        body = player.GetComponent<Rigidbody>();
        movement = player.GetComponent<PlayerMovement>();
        var panel = new GameObject("Consignes", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)panel.transform;
        rect.SetParent(hud.transform, false);
        rect.anchorMin = new Vector2(0.08f, 0f);
        rect.anchorMax = new Vector2(0.92f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.sizeDelta = new Vector2(0f, 78f);
        rect.anchoredPosition = new Vector2(0f, 18f);
        var image = panel.GetComponent<Image>();
        image.color = new Color(0.035f, 0.07f, 0.12f, 0.86f);
        image.raycastTarget = false;

        hint = new GameObject("Texte", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        hint.rectTransform.SetParent(rect, false);
        hint.rectTransform.anchorMin = Vector2.zero;
        hint.rectTransform.anchorMax = Vector2.one;
        hint.rectTransform.offsetMin = new Vector2(12f, 4f);
        hint.rectTransform.offsetMax = new Vector2(-12f, -4f);
        hint.font = font;
        hint.alignment = TextAlignmentOptions.Center;
        hint.enableAutoSizing = true;
        hint.fontSizeMin = 10f;
        hint.fontSizeMax = 21f;
        hint.raycastTarget = false;
        SetStage(0);
    }

    private void SetStage(int index)
    {
        stage = index;
        bool finished = stage == landings.Length - 1;
        hint.text = instructions[stage] + (finished ? "" : "\n<size=80%><color=#FFD56A>R pour réessayer</color></size>");
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(i == stage + 1);
    }

    private void Update()
    {
        Vector3 pos = body.position;
        if (stage + 1 < landings.Length && !player.IsClimbing)
        {
            Bounds deck = landings[stage + 1].bounds;
            float feet = pos.y - 1f;
            if (Mathf.Abs(feet - deck.max.y) < 0.16f && Mathf.Abs(body.linearVelocity.y) < 1f &&
                pos.x >= deck.min.x && pos.x <= deck.max.x && pos.z >= deck.min.z && pos.z <= deck.max.z)
                SetStage(stage + 1);
        }

        if (!Input.GetKeyDown(KeyCode.R)) return;
        if (stage == landings.Length - 1) SetStage(0);

        player.ReleaseForBounce();
        movement.NotifyGrabbed();
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = transform.GetChild(stage).position;
        body.rotation = transform.GetChild(stage).rotation;
    }
}
