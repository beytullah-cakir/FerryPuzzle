using UnityEngine;

public class HeartMove : MonoBehaviour
{
    [Header("Hareket ve Soluklaşma")]
    [SerializeField] private float moveSpeed = 60f;      // Piksel/saniye (aşağı yön)
    [SerializeField] private float fadeDuration = 1.0f;  // Kaç saniyede tamamen kaybolsun
    [SerializeField] private bool destroyOnComplete = true;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private float elapsed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / fadeDuration);

        // Aşağı doğru hareket
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition += Vector2.down * (moveSpeed * Time.deltaTime);
        }

        // 1'den 0'a doğru soluklaşma
        canvasGroup.alpha = 1f - progress;

        if (progress >= 1f && destroyOnComplete)
        {
            Destroy(gameObject);
        }
    }
}
