
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("AR")]
    [SerializeField] private Camera arCamera;

    [Header("Input")]
    [SerializeField] private InputActionReference tapAction;
    [SerializeField] private InputActionReference positionAction;

    [Header("Flare")]
    [SerializeField] private GameObject flarePrefab;
    [SerializeField] private LayerMask walkableLayer;

    private GameObject currentFlare;

    [Header("Dweller")]
    [SerializeField] private DwellerController dweller;

    [Header("UI")]
    [SerializeField] private Button calmButton;
    [SerializeField] private GameObject invalidIcon;
    [SerializeField] private GameObject calmIcon;

    [Header("Cooldowns")]
    [SerializeField] private float flareCooldown = 3f;
    [SerializeField] private float invalidCooldown = 0.5f;
    [SerializeField] private float feedbackDuration = 1f;

    private float nextInteractTime;
    private Coroutine feedbackCoroutine;

    private void OnEnable()
    {
        tapAction.action.Enable();
        positionAction.action.Enable();

        tapAction.action.performed += OnScreenTap;
    }

    private void OnDisable()
    {
        tapAction.action.performed -= OnScreenTap;

        tapAction.action.Disable();
        positionAction.action.Disable();
    }

    private void OnScreenTap(InputAction.CallbackContext context)
    {
        Vector2 screenPosition =
            positionAction.action.ReadValue<Vector2>();

        // Ignore taps on the Calm button.
        if (IsCalmButtonPressed(screenPosition))
            return;

        TryPlaceFlare(screenPosition);
    }

    private bool IsCalmButtonPressed(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = screenPosition;

        var results = new System.Collections.Generic.List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            Button hitButton =
                result.gameObject.GetComponentInParent<Button>();

            if (hitButton == calmButton)
                return true;
        }

        return false;
    }

    private void TryPlaceFlare(Vector2 screenPosition)
    {
        if (currentFlare != null)
            return;

        if (Time.time < nextInteractTime)
            return;

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            100f,
            walkableLayer))
        {
            currentFlare = Instantiate(
                flarePrefab,
                hit.point,
                Quaternion.identity
            );

            nextInteractTime = Time.time + flareCooldown;
        }
        else
        {
            nextInteractTime = Time.time + invalidCooldown;
            ShowFeedback(invalidIcon);
        }
    }

    public void CalmButtonPressed()
    {
        if (dweller != null && dweller.IsFleeing)
        {
            dweller.CalmClick = true;
        }
        else
        {
            ShowFeedback(calmIcon);
        }
    }

    private void ShowFeedback(GameObject icon)
    {
        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        invalidIcon.SetActive(false);
        calmIcon.SetActive(false);

        icon.SetActive(true);

        feedbackCoroutine =
            StartCoroutine(HideFeedback(icon));
    }

    private IEnumerator HideFeedback(GameObject icon)
    {
        yield return new WaitForSeconds(feedbackDuration);

        icon.SetActive(false);
        feedbackCoroutine = null;
    }
}
