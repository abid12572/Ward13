using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class ElevatorControl : MonoBehaviour, IInteractable
{
    [SerializeField] private SceneLoader sceneLoader;
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Light cabinLight;

    private GameObject panel;
    private Image fade;
    private TMP_Text floor;
    private Button travel;
    private Button close;
    private PlayerInteraction interaction;
    private ThirdPersonMovement movement;
    private ThirdPersonCamera orbit;
    private bool movementWasEnabled;
    private bool orbitWasEnabled;
    private CursorLockMode cursorLock;
    private bool cursorVisible;
    private bool transitioning;

    // Hospital level hook (Ward13.Story.ElevatorPanel): decides what floor 13 does in the hospital.
    // Returns text to show on the panel, or null when it handles the press itself.
    public static System.Func<string> Floor13Handler;

    public bool CanReach(PlayerInteraction player, Vector3 aimHeading)
    {
        if (!isActiveAndEnabled || panel && panel.activeSelf)
            return false;

        Vector3 origin = player.transform.position + Vector3.up * 0.25f;
        Vector3 offset = transform.position - origin;
        Vector3 heading = Vector3.ProjectOnPlane(offset, Vector3.up).normalized;
        float facing = Mathf.Max(Vector3.Dot(player.transform.forward, heading),
            Vector3.Dot(aimHeading, heading));
        // Cabin controls face inward, opposite the mounting transform's forward axis.
        return offset.sqrMagnitude <= 1.65f * 1.65f &&
            Vector3.Dot(offset, transform.forward) > 0f && facing >= 0.5f &&
            !Physics.Linecast(origin, transform.position,
                Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player"),
                QueryTriggerInteraction.Ignore);
    }

    public void Interact()
    {
        if (transitioning || panel && panel.activeSelf)
            return;

        var player = FindFirstObjectByType<PlayerInteraction>();
        if (!player)
            return;

        if (!panel)
            BuildInterface();

        interaction = player;
        movement = player.GetComponent<ThirdPersonMovement>();
        orbit = player.playerCamera ? player.playerCamera.GetComponent<ThirdPersonCamera>() : null;
        movementWasEnabled = movement && movement.enabled;
        orbitWasEnabled = orbit && orbit.enabled;
        cursorLock = Cursor.lockState;
        cursorVisible = Cursor.visible;
        if (movement)
            movement.enabled = false;
        if (orbit)
            orbit.enabled = false;
        interaction.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.SetActive(true);
    }

    private void Update()
    {
        if (panel && panel.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            Close();
    }

    private void Close()
    {
        if (transitioning || !panel || !panel.activeSelf)
            return;

        panel.SetActive(false);
        if (movement)
            movement.enabled = movementWasEnabled;
        if (orbit)
            orbit.enabled = orbitWasEnabled;
        if (interaction)
            interaction.enabled = true;
        Cursor.lockState = cursorLock;
        Cursor.visible = cursorVisible;
    }

    private void SelectFloor13()
    {
        if (transitioning || !panel.activeSelf)
            return;
        if (Floor13Handler != null)
        {
            string message = Floor13Handler();
            if (message != null) floor.text = message;
            else Close();
            return;
        }
        if (!sceneLoader || !Application.CanStreamedLevelBeLoaded("Ward13"))
        {
            floor.text = "FLOOR 13 · UNAVAILABLE";
            return;
        }

        transitioning = true;
        travel.interactable = false;
        close.interactable = false;
        floor.text = "CURRENT FLOOR · 13";
        StartCoroutine(Travel());
    }

    private IEnumerator Travel()
    {
        const float duration = 2.6f;
        float originalIntensity = cabinLight ? cabinLight.intensity : 0f;
        fade.gameObject.SetActive(true);
        Cursor.visible = false;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            fade.color = new Color(0f, 0f, 0f, Mathf.SmoothStep(0f, 1f, (elapsed - 0.6f) / 1.65f));
            if (cabinLight)
                cabinLight.intensity = originalIntensity * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(elapsed));
            yield return null;
        }
        fade.color = Color.black;
        yield return null;

        if (cabinLight)
            cabinLight.intensity = originalIntensity;
        Cursor.lockState = CursorLockMode.Locked;
        sceneLoader.LoadWard13();
    }

    private void BuildInterface()
    {
        if (!EventSystem.current)
        {
            var events = new GameObject("Elevator UI EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>();
        }

        var view = new GameObject("Elevator Floor Selection", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        view.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        view.GetComponent<Canvas>().sortingOrder = 30;
        var scaler = view.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 540f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        panel = AddImage(view.transform, "Elevator modal", new Color32(8, 13, 14, 203)).gameObject;
        var plate = AddImage(panel.transform, "Control plate", new Color32(31, 42, 43, 255));
        Place(plate.rectTransform, new Vector2(460, 428), Vector2.zero);
        var heading = AddLabel(plate.transform, "HOSPITAL ELEVATOR", 27);
        Place(heading.rectTransform, new Vector2(405, 40), new Vector2(0, 167));
        floor = AddLabel(plate.transform, "CURRENT FLOOR · 01", 16);
        Place(floor.rectTransform, new Vector2(390, 28), new Vector2(0, 128));

        for (int number = 1; number <= 12; number++)
        {
            int index = number - 1;
            var button = AddButton(plate.transform, number.ToString("00"), new Color32(61, 75, 76, 255),
                new Vector2(82, 41), new Vector2((index % 4 - 1.5f) * 93, 79 - index / 4 * 51));
            button.interactable = false;
        }
        travel = AddButton(plate.transform, "13", new Color32(125, 46, 49, 255),
            new Vector2(361, 49), new Vector2(0, -82));
        travel.onClick.AddListener(SelectFloor13);
        close = AddButton(plate.transform, "CLOSE  [ESC]", new Color32(62, 82, 80, 255),
            new Vector2(208, 38), new Vector2(0, -160));
        close.onClick.AddListener(Close);
        fade = AddImage(panel.transform, "Transition fade", Color.clear);
        fade.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    private Button AddButton(Transform parent, string text, Color color, Vector2 size, Vector2 position)
    {
        var image = AddImage(parent, "Floor " + text, color);
        Place(image.rectTransform, size, position);
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.disabledColor = new Color(0.65f, 0.65f, 0.65f, 0.7f);
        button.colors = colors;
        AddLabel(image.transform, text, 19f);
        return button;
    }

    private TMP_Text AddLabel(Transform parent, string text, float size)
    {
        var obj = new GameObject(text, typeof(RectTransform), typeof(TextMeshProUGUI));
        var label = obj.GetComponent<TextMeshProUGUI>();
        Stretch(label.rectTransform, parent);
        if (font)
            label.font = font;
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color32(240, 241, 230, 255);
        label.raycastTarget = false;
        return label;
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Stretch(image.rectTransform, parent);
        image.color = color;
        return image;
    }

    private static void Stretch(RectTransform rect, Transform parent)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rect, Vector2 size, Vector2 position)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }
}
