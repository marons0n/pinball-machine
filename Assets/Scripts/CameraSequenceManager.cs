// using System.Collections;
// using UnityEngine;
// using Unity.Cinemachine;
// using UnityEngine.InputSystem;


// public class CameraSequenceManager : MonoBehaviour
// {
//     [SerializeField] private CinemachineCamera cam_Menu;
//     [SerializeField] private CinemachineCamera cam_CoinSlot;
//     [SerializeField] private CinemachineCamera cam_StartButton;
//     [SerializeField] private CinemachineCamera cam_Gameplay;
//     [SerializeField] private float dwellTime = 2f;
//     [SerializeField] private BlinkingLight startButtonLight;
//     [SerializeField] private GameObject playButtonUI;
//     [SerializeField] private GameObject titleTextUI;

//     [SerializeField] private AudioSource audioSource;
//     [SerializeField] private AudioClip buttonClickSound;

//     public static bool SequenceComplete = false;
//     public static bool StartButtonPressed = false;

//     private const int ActivePriority   = 11;
//     private const int InactivePriority = 10;

//     private void Awake()
//     {
//         cam_Menu.Priority        = ActivePriority;
//         cam_CoinSlot.Priority    = InactivePriority;
//         cam_StartButton.Priority = InactivePriority;
//         cam_Gameplay.Priority    = InactivePriority;
//     }

//     private void Update()
//     {
//         if (Mouse.current.leftButton.wasPressedThisFrame)
//         {
//             Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
//             if (Physics.Raycast(ray, out RaycastHit hit))
//             {
//                 Debug.Log("Hit: " + hit.collider.gameObject.name);

//                 // Add this:
//                 if (hit.collider.CompareTag("StartButton"))
//                 {
//                     StartButtonPressed = true;
//                 }
//             }
//         }
//     }

//     // Called by the PlayButton canvas button OnClick
//     public void OnPlayButtonClicked()
//     {
//         audioSource.PlayOneShot(buttonClickSound);  // ← add this
//         playButtonUI.SetActive(false);
//         titleTextUI.SetActive(false);
//         StartCoroutine(SequenceCameras());
//     }

//     private IEnumerator SequenceCameras()
//     {
//         // Cam_Menu
//         yield return new WaitForSeconds(dwellTime);

//         // Cam_CoinSlot
//         SetActive(cam_CoinSlot);
//         yield return new WaitForSeconds(dwellTime);

//         // Cam_StartButton — wait for physical button press
//         SetActive(cam_StartButton);
//         startButtonLight.StartBlinking();
//         yield return new WaitUntil(() => StartButtonPressed);
//         startButtonLight.StopBlinking();

//         // Cam_Gameplay
//         SetActive(cam_Gameplay);
//         SequenceComplete = true;
//     }

//     private void SetActive(CinemachineCamera cam)
//     {
//         cam_Menu.Priority        = InactivePriority;
//         cam_CoinSlot.Priority    = InactivePriority;
//         cam_StartButton.Priority = InactivePriority;
//         cam_Gameplay.Priority    = InactivePriority;

//         cam.Priority = ActivePriority;
//     }
// }

using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraSequenceManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cam_Menu;
    [SerializeField] private CinemachineCamera cam_CoinSlot;
    [SerializeField] private CinemachineCamera cam_StartButton;
    [SerializeField] private CinemachineCamera cam_Gameplay;
    [SerializeField] private float dwellTime = 2f;
    [SerializeField] private BlinkingLight startButtonLight;
    [SerializeField] private GameObject playButtonUI;
    [SerializeField] private GameObject titleTextUI;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip buttonClickSound;
    private AudioSource lightsOnAudio;

    // Lights — hardcoded by name, pairs turn on together
    private Light[][] lightPairs;
    private const float LightStepDelay = 0.1f;

    public static bool SequenceComplete = false;
    public static bool StartButtonPressed = false;

    private const int ActivePriority   = 11;
    private const int InactivePriority = 10;

    private void Awake()
    {
        cam_Menu.Priority        = ActivePriority;
        cam_CoinSlot.Priority    = InactivePriority;
        cam_StartButton.Priority = InactivePriority;
        cam_Gameplay.Priority    = InactivePriority;

        InitLights();
    }

    private void InitLights()
{
    // Find the Lights_On audio source
    GameObject lightsOnObj = GameObject.Find("Lights_On");
    if (lightsOnObj != null)
        lightsOnAudio = lightsOnObj.GetComponent<AudioSource>();

    // Build pairs: l1+l1.001, l2+l2.001, ... l10+l10.001
    lightPairs = new Light[10][];
    for (int i = 1; i <= 10; i++)
    {
        string nameA = $"l{i}";
        string nameB = $"l{i}.001";

        GameObject objA = GameObject.Find(nameA);
        GameObject objB = GameObject.Find(nameB);

        Light lightA = objA != null ? objA.GetComponent<Light>() : null;
        Light lightB = objB != null ? objB.GetComponent<Light>() : null;

        lightPairs[i - 1] = new Light[] { lightA, lightB };

        if (lightA != null) lightA.enabled = false;
        if (lightB != null) lightB.enabled = false;
    }
}

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Hit: " + hit.collider.gameObject.name);
                if (hit.collider.CompareTag("StartButton"))
                {
                    StartButtonPressed = true;
                }
            }
        }
    }

    // Called by the PlayButton canvas button OnClick
    public void OnPlayButtonClicked()
    {
        audioSource.PlayOneShot(buttonClickSound);
        playButtonUI.SetActive(false);
        titleTextUI.SetActive(false);
        StartCoroutine(SequenceCameras());
    }

    private IEnumerator SequenceCameras()
    {
        // Cam_Menu
        yield return new WaitForSeconds(dwellTime);

        // Cam_CoinSlot
        SetActive(cam_CoinSlot);
        yield return new WaitForSeconds(dwellTime);

        // Cam_StartButton — wait for physical button press
        SetActive(cam_StartButton);
        startButtonLight.StartBlinking();
        yield return new WaitUntil(() => StartButtonPressed);
        startButtonLight.StopBlinking();

        // Cam_Gameplay — then cascade lights on
        SetActive(cam_Gameplay);
        SequenceComplete = true;
        StartCoroutine(CascadeLightsOn());
    }

    private IEnumerator CascadeLightsOn()
{
    yield return new WaitForSeconds(1f);

    if (lightsOnAudio != null) lightsOnAudio.Play();
    yield return new WaitForSeconds(1f);

    foreach (Light[] pair in lightPairs)
    {
        foreach (Light l in pair)
        {
            if (l != null) l.enabled = true;
        }
        yield return new WaitForSeconds(LightStepDelay);
    }
}

    private void SetActive(CinemachineCamera cam)
    {
        cam_Menu.Priority        = InactivePriority;
        cam_CoinSlot.Priority    = InactivePriority;
        cam_StartButton.Priority = InactivePriority;
        cam_Gameplay.Priority    = InactivePriority;
        cam.Priority = ActivePriority;
    }
}