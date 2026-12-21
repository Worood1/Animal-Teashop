using System.Collections;
using UnityEngine;
using TMPro;

public class CustomerManager : MonoBehaviour
{
    public static CustomerManager Instance;

    [Header("Customer Setup")]
    public CustomerProfile[] customerProfiles;
    public Transform walkinSpawnPoint;
    public Transform leaveSpawnPoint; 
    public Transform counterPoint;

    [Header("Dialogue Display")]
    public TMP_Text dialogueText;

    [Header("Speech Bubble")]
    public GameObject speechBubble;
    public OrderIconDisplay orderIcons;

    [Header("Pacing")]
    public float walkInDuration = 1f;
    public float leaveDuration = 1f;
    public float arrivalLineDuration = 1.5f;
    public float reactionLineDuration = 1.5f;
    public float delayBetweenCustomers = 1f;
    public float initialDelay = 1f; 
    

    private GameObject currentCustomerObject;
    public CustomerProfile CurrentProfile { get; private set; }

    public Highlightable CurrentCustomerHighlight { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ClearLine(); 
        StartCoroutine(SpawnAfterDelay(initialDelay));
    }

    public void SpawnNextCustomer()
    {
        CustomerProfile profile = customerProfiles[Random.Range(0, customerProfiles.Length)];
        CurrentProfile = profile;

        currentCustomerObject = Instantiate(profile.prefab, walkinSpawnPoint.position, Quaternion.identity);
        CurrentCustomerHighlight = currentCustomerObject.GetComponent<Highlightable>();

        StartCoroutine(WalkInThenArrive(profile));
    }

    private IEnumerator WalkInThenArrive(CustomerProfile profile)
    {
        yield return StartCoroutine(WalkTo(currentCustomerObject.transform, counterPoint.position, walkInDuration));

        ShowLine(profile.arrivalLine);
        yield return new WaitForSeconds(arrivalLineDuration);

        OrderManager.Instance.GenerateOrder(profile);
        ShowLine("");
        if (orderIcons != null)
        {
            orderIcons.Show(OrderManager.Instance.currentOrder);
        }
    }

    private IEnumerator WalkTo(Transform mover, Vector3 target, float duration)
    {
        Vector3 start = mover.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            mover.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        mover.position = target; 
    }

    // Called by Customer.cs after a serve attempt
    public void CustomerServed(bool wasCorrect)
    {
        StartCoroutine(ServedSequence(wasCorrect));
    }

    private IEnumerator ServedSequence(bool wasCorrect)
    {
        ShowLine(wasCorrect ? CurrentProfile.correctLine : CurrentProfile.wrongLine);
        yield return new WaitForSeconds(reactionLineDuration);

        ClearLine();

        yield return StartCoroutine(WalkTo(currentCustomerObject.transform, leaveSpawnPoint.position, leaveDuration));

        if (currentCustomerObject != null)
        {
            Destroy(currentCustomerObject);
            currentCustomerObject = null;
        }

        ScoreManager.Instance.RecordServe(wasCorrect);
        DayManager.Instance.RecordCustomerServed();

        if (DayManager.Instance.IsDayComplete())
            yield break; 

        yield return StartCoroutine(SpawnAfterDelay(delayBetweenCustomers));
    }

    private IEnumerator SpawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnNextCustomer();
    }

    public void ShowLine(string line)
    {
        if (orderIcons != null) orderIcons.Clear();
        if (dialogueText != null) dialogueText.text = line;
        if (speechBubble != null) speechBubble.SetActive(true);
    }

    public void ClearLine()
    {
        if (orderIcons != null) orderIcons.Clear();
        if (dialogueText != null) dialogueText.text = "";
        if (speechBubble != null) speechBubble.SetActive(false);
    }
}