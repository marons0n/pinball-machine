using System.Collections;
using UnityEngine;

public class PhysicalStartButton : MonoBehaviour
{
    [SerializeField] private float pushDistance = 0.05f;
    [SerializeField] private float pushSpeed = 8f;

    private Vector3 originalPosition;
    private bool isAnimating = false;

    private void Start()
    {
        originalPosition = transform.localPosition;
    }

    // private void OnMouseDown()
    // {
    //     Debug.Log("Start button clicked!");  // ← add this
    //     if (isAnimating) return;
    //     StartCoroutine(PressButton());
    // }

    private IEnumerator PressButton()
    {
        isAnimating = true;

        Vector3 pressedPosition = originalPosition - transform.forward * pushDistance;

        // Push in
        while (Vector3.Distance(transform.localPosition, pressedPosition) > 0.001f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                pressedPosition,
                pushSpeed * Time.deltaTime
            );
            yield return null;
        }

        CameraSequenceManager.StartButtonPressed = true;

        // Pop back out
        while (Vector3.Distance(transform.localPosition, originalPosition) > 0.001f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                originalPosition,
                pushSpeed * Time.deltaTime
            );
            yield return null;
        }

        isAnimating = false;
    }
}