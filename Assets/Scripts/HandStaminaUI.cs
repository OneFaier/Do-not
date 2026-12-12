using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Une jauge par main, synchronisée avec la vraie stamina de HandStamina.
/// Apparaît dès que la main commence à se fatiguer (prise) et disparaît
/// une fois la stamina entièrement récupérée.
/// Ne modifie ni PlayerClimbingControler ni HandStamina.
/// </summary>
public class HandStaminaUI : MonoBehaviour
{
    [System.Serializable]
    public class HandBar
    {
        public CanvasGroup group;   // racine de la jauge (pour le fondu)
        public Image fillImage;     // Image Type = Filled
    }

    [Header("Références")]
    [SerializeField] private HandStamina handStamina;
    [SerializeField] private HandBar leftBar;
    [SerializeField] private HandBar rightBar;

    [Header("Réglages")]
    [SerializeField] private float fadeSpeed = 8f;

    [Tooltip("Couleur de la jauge selon la stamina (0 = vide, 1 = pleine).")]
    [SerializeField] private Gradient colorByStamina = DefaultGradient();

    private void Start()
    {
        if (!handStamina) handStamina = FindFirstObjectByType<HandStamina>();

        SetAlpha(leftBar, 0f);
        SetAlpha(rightBar, 0f);
    }

    private void Update()
    {
        if (!handStamina) return;

        UpdateBar(leftBar, handStamina.LeftNormalized);
        UpdateBar(rightBar, handStamina.RightNormalized);
    }

    private void UpdateBar(HandBar bar, float stamina)
    {
        if (bar == null || !bar.group || !bar.fillImage) return;

        bar.fillImage.fillAmount = stamina;
        bar.fillImage.color = colorByStamina.Evaluate(stamina);

        // Visible tant que la main n'est pas totalement reposée
        float targetAlpha = stamina < 0.999f ? 1f : 0f;
        bar.group.alpha = Mathf.MoveTowards(bar.group.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
    }

    private void SetAlpha(HandBar bar, float alpha)
    {
        if (bar != null && bar.group) bar.group.alpha = alpha;
    }

    private static Gradient DefaultGradient()
    {
        var g = new Gradient();
        g.SetKeys(
            new[]
            {
                new GradientColorKey(Color.red, 0f),
                new GradientColorKey(new Color(1f, 0.6f, 0f), 0.4f),
                new GradientColorKey(Color.green, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            });
        return g;
    }
}
