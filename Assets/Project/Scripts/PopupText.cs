using System.Collections;
using UnityEngine;
using TMPro;

public class PopupText : MonoBehaviour
{
    public TMP_Text label;
    public float floatDistance = 40f; // in UI pixels
    public float duration = 1f;

    private RectTransform rt;
    private Vector2 startPos;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    public void Play(string text, Color color)
    {
        gameObject.SetActive(true);
        label.text = text;
        label.color = color;

        startPos = rt.anchoredPosition;
        StopAllCoroutines();
        StartCoroutine(FloatAndFade());
    }

    private IEnumerator FloatAndFade()
    {
        float elapsed = 0f;
        Color startColor = label.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            rt.anchoredPosition = startPos + Vector2.up * (floatDistance * t);

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, t);
            label.color = c;

            yield return null;
        }

        gameObject.SetActive(false);
        rt.anchoredPosition = startPos; // reset for next use
    }
}