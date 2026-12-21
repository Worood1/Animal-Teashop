using UnityEngine;

public class Kettle : MonoBehaviour
{
    private void OnMouseDown()
    {
        AudioManager.Instance.PlayBrew();
        CupManager.Instance.BrewSelectedTea();
    }
}
