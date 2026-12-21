using UnityEngine;

public class Highlightable : MonoBehaviour
{
    public GameObject outlineObject; // the tinted, scaled-up duplicate sprite

    public void SetHighlight(bool on)
    {
        if (outlineObject != null)
            outlineObject.SetActive(on);
    }
}