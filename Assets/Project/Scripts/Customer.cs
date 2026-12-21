using UnityEngine;

public class Customer : MonoBehaviour
{
    private void OnMouseDown()
    {
        bool isCorrect = CupManager.Instance.ServeCup();
        CustomerManager.Instance.CustomerServed(isCorrect);
    }
}