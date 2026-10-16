using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InspectionManager : MonoBehaviour
{
    public Transform mainCamera;

    public ThirdPersonMovement playerMovement;
    public ThirdPersonCamera thirdPersonCamera;
    public PlayerInteraction playerInteraction;
    public GameObject documentPanel;
    public GameObject interactionText;
    public GameObject objectiveText;
    public TMP_Text documentTitleText;
    public TMP_Text documentBodyText;

    private bool isInspecting = false;
    private float exitDelay = 0f;

    public bool IsInspecting => isInspecting;

    void Update()
    {
        if (!isInspecting)
            return;

        if (exitDelay > 0f)
        {
            exitDelay -= Time.deltaTime;
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame ||
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                StopInspection();
            }
        }
    }

    public void StartInspection(Transform inspectionPoint)
    {
        if (isInspecting || inspectionPoint == null)
            return;

        isInspecting = true;
        documentPanel.SetActive(true);
        interactionText.SetActive(false);
        objectiveText.SetActive(false);

        // Prevent the same E press from instantly closing inspection mode.
        exitDelay = 0.25f;

        playerMovement.enabled = false;
        thirdPersonCamera.enabled = false;
        playerInteraction.enabled = false;

        mainCamera.position = inspectionPoint.position;
        mainCamera.rotation = inspectionPoint.rotation;
    }

    public void StopInspection()
    {
        if (!isInspecting)
            return;

        isInspecting = false;
        documentPanel.SetActive(false);
        interactionText.SetActive(true);
        objectiveText.SetActive(true);

        playerMovement.enabled = true;
        thirdPersonCamera.enabled = true;
        playerInteraction.enabled = true;
    }

    public void SetDocumentContent(string title, string body)
    {
        documentTitleText.text = title;
        documentBodyText.text = body;
    }

    void Start()
    {
        if (documentPanel != null)
        {
            documentPanel.SetActive(false);
        }
    }
}