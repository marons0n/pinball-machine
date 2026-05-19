using System.Collections;
using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
    [SerializeField] private float blinkInterval = 0.5f;

    private Light pointLight;
    private Coroutine blinkCoroutine;

    private void Awake()
    {
        pointLight = GetComponent<Light>();
        pointLight.enabled = false;
    }

    public void StartBlinking()
    {
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        blinkCoroutine = StartCoroutine(Blink());
    }

    public void StopBlinking()
    {
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        pointLight.enabled = false;
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            pointLight.enabled = !pointLight.enabled;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}