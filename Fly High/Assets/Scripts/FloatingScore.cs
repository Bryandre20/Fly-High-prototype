using UnityEngine;
using TMPro;

public class FloatingScore : MonoBehaviour
{
    public TMP_Text popupText;
    public float floatSpeed = 50f;
    public float fadeDuration = 1f;

    private CanvasGroup canvasGroup;
    private float timer;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);
        timer += Time.deltaTime;
        canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

        if (timer >= fadeDuration)
            Destroy(gameObject);
    }

    public void SetText(string text)
    {
        popupText.text = text;
    }
}