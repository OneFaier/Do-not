using System;
using UnityEngine;

public class GoToTarget : MonoBehaviour
{
    public Transform[] targets;

    [Tooltip("Chaque touche correspond à la cible du même index. None désactive le raccourci.")]
    [SerializeField] private KeyCode[] targetKeys = Array.Empty<KeyCode>();

    [Header("Déplacement")]
    public bool smooth = false;     // false = téléportation instantanée
    public float speed = 10f;       // vitesse si smooth = true

    private Transform currentTarget;

    private void OnValidate()
    {
        ResizeTargetKeys();
    }

    private void Awake()
    {
        ResizeTargetKeys();
    }

    private void ResizeTargetKeys()
    {
        int previousCount = targetKeys?.Length ?? 0;
        int targetCount = targets?.Length ?? 0;
        Array.Resize(ref targetKeys, targetCount);

        for (int i = previousCount; i < Mathf.Min(targetCount, 9); i++)
            targetKeys[i] = KeyCode.Alpha1 + i;
    }

    void Update()
    {
        int targetCount = targets?.Length ?? 0;
        if (targetKeys.Length != targetCount)
            ResizeTargetKeys();

        for (int i = 0; i < targetCount; i++)
        {
            KeyCode key = targetKeys[i];
            if (key != KeyCode.None && Input.GetKeyDown(key))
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
