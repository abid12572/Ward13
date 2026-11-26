using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject haiderPrefab;
    public GameObject areebaPrefab;
    public GameObject abidPrefab;

    public Transform spawnPoint;

    private void Start()
    {
        SpawnSelectedCharacter();
    }

    private void SpawnSelectedCharacter()
    {
        GameObject selectedPrefab = null;

        if (CharacterSelectionManager.SelectedCharacter == "Haider")
        {
            selectedPrefab = haiderPrefab;
        }
        else if (CharacterSelectionManager.SelectedCharacter == "Areeba")
        {
            selectedPrefab = areebaPrefab;
        }
        else if (CharacterSelectionManager.SelectedCharacter == "Abid")
        {
            selectedPrefab = abidPrefab;
        }

        if (selectedPrefab != null)
        {
            GameObject player = Instantiate(
                selectedPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            Camera mainCamera = Camera.main;

            if (mainCamera != null)
            {
                ThirdPersonMovement movement =
                    player.GetComponent<ThirdPersonMovement>();

                if (movement != null)
                {
                    movement.cameraTransform = mainCamera.transform;
                }

                ThirdPersonCamera cameraController =
                    mainCamera.GetComponent<ThirdPersonCamera>();

                Transform cameraTarget =
                    player.transform.Find("CameraTarget");

                if (cameraController != null && cameraTarget != null)
                {
                    cameraController.target = cameraTarget;
                }
            }
        }
        else
        {
            Debug.LogWarning("No character was selected.");
        }
    }
}