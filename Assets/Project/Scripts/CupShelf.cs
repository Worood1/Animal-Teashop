using UnityEngine;

public class CupShelf : MonoBehaviour
{
    private void OnMouseDown()
    {
        CupManager.Instance.PlaceCup();
    }
}