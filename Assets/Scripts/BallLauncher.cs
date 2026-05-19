using UnityEngine;
using UnityEngine.InputSystem;

public class BallLauncher : MonoBehaviour
{
    [SerializeField] private Rigidbody ball;
    [SerializeField] private Transform launchPoint;
    [SerializeField] private Transform resetPosition;
    [SerializeField] private float minLaunchForce = 5f;
    [SerializeField] private float maxLaunchForce = 5f;
    [SerializeField] private float maxChargeTime = 2f;

    private float chargeTime = 0f;
    private bool isCharging = false;
    private bool ballLaunched = false;

    private void Update()
    {
        if (!CameraSequenceManager.SequenceComplete) return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetBall();
        }

        if (ballLaunched) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isCharging = true;
            chargeTime = 0f;
        }

        if (isCharging && Keyboard.current.spaceKey.isPressed)
        {
            chargeTime += Time.deltaTime;
            chargeTime = Mathf.Clamp(chargeTime, 0f, maxChargeTime);
        }

        if (isCharging && !Keyboard.current.spaceKey.isPressed)
        {
            LaunchBall();
        }
    }

    private void LaunchBall()
    {
        float chargePercent = chargeTime / maxChargeTime;
        float force = Mathf.Lerp(minLaunchForce, maxLaunchForce, chargePercent);

        ball.transform.position = launchPoint.position;
        ball.linearVelocity = Vector3.zero;
        ball.angularVelocity = Vector3.zero;
        ball.AddForce(launchPoint.right * force, ForceMode.Impulse);

        isCharging = false;
        ballLaunched = true;
    }

    private void ResetBall()
    {
        ball.linearVelocity = Vector3.zero;
        ball.angularVelocity = Vector3.zero;
        ball.transform.position = resetPosition.position;
        isCharging = false;
        ballLaunched = false;
    }
}