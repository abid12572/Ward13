
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public TextMeshProUGUI interactionText;

    void Start()
    {
        // Automatically find the Main Camera
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        // Interaction text is optional for now
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.SphereCast(
            ray,
            0.35f,
            out RaycastHit hit,
            interactionDistance))
        {
            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                if (interactionText != null)
                {
                    interactionText.gameObject.SetActive(true);
                }

                if (Keyboard.current != null &&
                    Keyboard.current.eKey.wasPressedThisFrame)
                {
                    interactable.Interact();
                }

                return;
            }
        }

        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(false);
        }
    }
}
