using UnityEngine;

public class TrashCan : MonoBehaviour
{
    private void OnMouseDown()
    {
        CupManager.Instance.ThrowAwayCup();
        AudioManager.Instance.PlayTrash();
    }
}