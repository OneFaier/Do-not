using UnityEngine;

public class GoToTarget : MonoBehaviour
{
    [Tooltip("Cible n°1 = touche 1, cible n°2 = touche 2, etc. (max 9)")]
    public Transform[] targets;

    [Header("Déplacement")]
    public bool smooth = false;     // false = téléportation instantanée
    public float speed = 10f;       // vitesse si smooth = true

    private Transform currentTarget;

    void Update()
    {
        // Détecte les touches 1 à 9 (clavier principal + pavé numérique)
        for (int i = 0; i < targets.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                GoTo(targets[i]);
            }
        }

        // Déplacement progressif
        if (smooth && currentTarget != null)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, currentTarget.position, speed * Time.deltaTime);

            if (transform.position == currentTarget.position)
                currentTarget = null;
        }
    }

    void GoTo(Transform target)
    {
        if (target == null) return;

        if (smooth)
            currentTarget = target;
        else
            transform.position = target.position;
    }
}
