using UnityEngine;
using UnityEngine.InputSystem;

public class Flipper : MonoBehaviour
{
    [SerializeField] private bool isLeftFlipper = true;
    [SerializeField] private float flipSpeed = 20f;

    private float restAngle;
    private float flipAngle;
    private float targetAngle;
    private AudioSource hitAudio;
    private bool wasPressed = false;

    private void Start()
    {
        restAngle  = isLeftFlipper ? -60f : 60f;
        flipAngle  = isLeftFlipper ? -120f : 120f;
        targetAngle = restAngle;

        GameObject hitObj = GameObject.Find("Hit");
        if (hitObj != null)
            hitAudio = hitObj.GetComponent<AudioSource>();
    }

    private void Update()
    {
        bool pressed = isLeftFlipper
            ? Keyboard.current.leftArrowKey.isPressed
            : Keyboard.current.rightArrowKey.isPressed;

        // Only play on the initial press, not while held
        if (pressed && !wasPressed)
        {
            if (hitAudio != null) hitAudio.Play();
        }

        wasPressed = pressed;
        targetAngle = pressed ? flipAngle : restAngle;
    }

    private void FixedUpdate()
    {
        float currentAngle = transform.localEulerAngles.z;
        if (currentAngle > 180f) currentAngle -= 360f;
        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, flipSpeed * Time.fixedDeltaTime);
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            transform.localEulerAngles.y,
            newAngle
        );
    }
}