using UnityEngine;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public sealed class MovingPlatform : MonoBehaviour
{
    [Header("Trajet")]
    [SerializeField] private Rigidbody platform;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Tooltip("Vitesse maximale au milieu du trajet, en mètres par seconde.")]
    [SerializeField, Min(0f)] private float speed = 3f;
    [Tooltip("Durée de la pause à chaque extrémité, en secondes.")]
    [SerializeField, Min(0f)] private float waitTime = 1f;

    public Rigidbody Body => platform;
    public Vector3 Velocity { get; private set; }
    public Vector3 PreviousVelocity { get; private set; }

    private bool towardsB = true;
    private float progress;
    private float remainingWait;

    private void Start()
    {
        if (!platform || !pointA || !pointB || !platform.isKinematic ||
            pointA.IsChildOf(platform.transform) || pointB.IsChildOf(platform.transform))
        {
            Debug.LogError("Assigne un Rigidbody cinématique et deux points indépendants du plateau.", this);
            enabled = false;
            return;
        }

        platform.position = pointA.position;
        remainingWait = waitTime;
    }

    private void FixedUpdate()
    {
        PreviousVelocity = Velocity;
        Velocity = Vector3.zero;
        float dt = Time.fixedDeltaTime;
        if (remainingWait > 0f)
        {
            remainingWait = Mathf.Max(0f, remainingWait - dt);
            if (remainingWait < 0.00001f) remainingWait = 0f;
            return;
        }

        Vector3 from = towardsB ? pointA.position : pointB.position;
        Vector3 to = towardsB ? pointB.position : pointA.position;
        float distance = Vector3.Distance(from, to);
        if (distance < 0.0001f || speed <= 0f) return;

        // La dérivée maximale de SmoothStep vaut 1,5. La vitesse de pointe reste celle choisie.
        progress = Mathf.MoveTowards(progress, 1f, speed * dt / (1.5f * distance));
        if (1f - progress < 0.00001f) progress = 1f;
        Vector3 next = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress));
        Velocity = (next - platform.position) / dt;
        platform.MovePosition(next);

        if (progress >= 1f)
        {
            progress = 0f;
            towardsB = !towardsB;
            remainingWait = waitTime;
        }
    }

    private void OnDrawGizmos()
    {
        if (!pointA || !pointB) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pointA.position, pointB.position);
        Gizmos.DrawWireSphere(pointA.position, 0.18f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pointB.position, 0.18f);
    }
}
