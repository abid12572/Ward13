using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class Ward13Loop : MonoBehaviour
{
    public TMP_Text objective;
    public InspectionManager inspection;
    public NavMeshAgent hale;
    public Light encounterLight;
    public Transform exitHinge;
    public bool ExitOpen => exitOpen;

    private PlayerInteraction player;
    private ThirdPersonCamera orbit;
    private ThirdPersonMovement movement;
    private SceneLoader loader;
    private Animator haleAnimator;
    private bool discovered, chasing, hasKey, exitOpen, finished;
    private float nextPath;
    private TMP_Text feedback;
    private RectTransform overlay;

    private const string RecordTitle = "WARD 13 / CONFIDENTIAL MEDICAL RECORD";
    private const string RecordBody = "<b>UNAUTHORIZED TREATMENT PROGRAM</b>\nAttending physician: Dr. Hale\n\nPatients were subjected to experimental procedures without authorization. Several were reported missing, yet their records remained active.\n\nThe hospital ordered the ward sealed. Dr. Hale refused to end the program.\n\n<b>Final entry:</b> I left the emergency exit key in the east patient room. If you find this, take it and leave.";

    private void Awake()
    {
        loader = gameObject.AddComponent<SceneLoader>();
        haleAnimator = hale.GetComponentInChildren<Animator>(true);
        overlay = CreateCanvas("Ward 13 overlays", 45);
        feedback = Label(overlay, "", 21, new Vector2(760, 42), new Vector2(0, -180));
        var document = Panel(overlay, new Vector2(720, 450));
        inspection.documentPanel = document.gameObject;
        inspection.documentTitleText = Label(document, "", 27, new Vector2(660, 52), new Vector2(0, 178));
        var body = Label(document, "", 23, new Vector2(630, 282), new Vector2(0, 1));
        body.alignment = TextAlignmentOptions.TopLeft;
        inspection.documentBodyText = body;
        Label(document, "E / ESC   RETURN", 18, new Vector2(660, 37), new Vector2(0, -185));
        document.gameObject.SetActive(false);
        objective.text = "FIND OUT WHAT HAPPENED HERE";
    }

    private bool BindPlayer()
    {
        if (player != null) return true;
        player = FindAnyObjectByType<PlayerInteraction>();
        if (!player || !Camera.main) return false;
        orbit = Camera.main.GetComponent<ThirdPersonCamera>();
        movement = player.GetComponent<ThirdPersonMovement>();
        inspection.mainCamera = Camera.main.transform;
        inspection.thirdPersonCamera = orbit;
        inspection.playerMovement = movement;
        inspection.playerInteraction = player;
        return orbit && movement;
    }

    public void ReadRecord(Transform view)
    {
        if (finished || inspection.IsInspecting || !BindPlayer()) return;
        inspection.SetDocumentContent(RecordTitle, RecordBody);
        inspection.StartInspection(view);
        if (!discovered)
        {
            discovered = true;
            objective.text = "FIND THE ESCAPE KEY";
        }
    }

    public void CollectKey(GameObject item)
    {
        if (!discovered)
        {
            ShowFeedback("Read the record in the treatment room first.");
            return;
        }
        if (hasKey || finished) return;
        hasKey = true;
        item.SetActive(false);
        objective.text = "UNLOCK THE EMERGENCY EXIT";
        ShowFeedback("Emergency exit key collected.");
    }

    public void UseExit()
    {
        if (exitOpen || finished) return;
        if (!hasKey)
        {
            ShowFeedback("Emergency exit locked. Find the key.");
            return;
        }
        exitOpen = true;
        objective.text = "ESCAPE WARD 13";
        ShowFeedback("Emergency exit unlocked.");
        StartCoroutine(OpenExit());
    }

    private IEnumerator OpenExit()
    {
        Quaternion start = exitHinge.localRotation;
        Quaternion end = start * Quaternion.Euler(0, -92, 0);
        for (float t = 0; t < 1; t += Time.deltaTime * 2.5f)
        {
            exitHinge.localRotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }
        exitHinge.localRotation = end;
    }

    public void Escape(Collider entrant)
    {
        if (!finished && exitOpen && BindPlayer() && entrant.GetComponentInParent<PlayerInteraction>() == player)
        {
            StopPlay();
            StartCoroutine(LoadEnding());
        }
    }

    private void Update()
    {
        if (finished || !discovered || !BindPlayer()) return;
        if (inspection.IsInspecting)
        {
            if (hale.isOnNavMesh) hale.isStopped = true;
            return;
        }
        if (!chasing)
        {
            chasing = true;
            if (!NavMesh.SamplePosition(hale.transform.position, out var nav, 1f, NavMesh.AllAreas))
            {
                Debug.LogError("Ward 13: Hale's encounter marker has no nearby navigation surface.");
                return;
            }
            hale.transform.position = nav.position;
            hale.gameObject.SetActive(true);
            StartCoroutine(Flicker());
            nextPath = Time.time + 1.1f;
        }
        if (!hale.isOnNavMesh) return;
        hale.isStopped = false;
        if (Time.time >= nextPath)
        {
            hale.SetDestination(player.transform.position);
            nextPath = Time.time + 0.18f;
        }
        if (haleAnimator) haleAnimator.SetFloat("Speed", hale.velocity.magnitude, 0.12f, Time.deltaTime);

        Vector3 from = hale.transform.position + Vector3.up;
        Vector3 to = player.transform.position + Vector3.up * 0.25f;
        int walls = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");
        if ((from - to).sqrMagnitude <= 1.27f * 1.27f &&
            !Physics.Linecast(from, to, walls, QueryTriggerInteraction.Ignore))
            Capture();
    }

    private IEnumerator Flicker()
    {
        if (!encounterLight) yield break;
        float original = encounterLight.intensity;
        for (int i = 0; i < 6; i++)
        {
            encounterLight.intensity = i % 2 == 0 ? original * 0.12f : original;
            yield return new WaitForSeconds(0.11f);
        }
        encounterLight.intensity = original;
    }

    private void ShowFeedback(string message)
    {
        CancelInvoke(nameof(ClearFeedback));
        feedback.text = message;
        Invoke(nameof(ClearFeedback), 3f);
    }

    private void ClearFeedback() => feedback.text = "";

    private void StopPlay()
    {
        finished = true;
        player.enabled = false;
        orbit.enabled = false;
        movement.enabled = false;
        if (hale.isOnNavMesh) hale.isStopped = true;
        if (haleAnimator) haleAnimator.SetFloat("Speed", 0f);
    }

    private void Capture()
    {
        StopPlay();
        EnsureEventSystem();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        var panel = Panel(overlay, new Vector2(580, 285));
        Label(panel, "DR. HALE FOUND YOU", 34, new Vector2(550, 65), new Vector2(0, 75));
        AddButton(panel, "RETRY", new Vector2(0, 0), loader.LoadWard13);
        AddButton(panel, "MAIN MENU", new Vector2(0, -67), loader.LoadMainMenu);
    }

    private IEnumerator LoadEnding()
    {
        var fade = Panel(overlay, new Vector2(3200, 2200)).GetComponent<Image>();
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime)
        {
            fade.color = new Color(0, 0, 0, t);
            yield return null;
        }
        loader.LoadVerticalSliceEnd();
    }

    public static RectTransform CreateCanvas(string title, int order)
    {
        var root = new GameObject(title, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        return (RectTransform)root.transform;
    }

    public static RectTransform Panel(RectTransform parent, Vector2 size)
    {
        var box = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)box.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = size;
        box.GetComponent<Image>().color = new Color(0.035f, 0.047f, 0.046f, 0.98f);
        return rect;
    }

    public static TMP_Text Label(RectTransform parent, string value, float size, Vector2 bounds, Vector2 position)
    {
        var label = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.sizeDelta = bounds;
        label.rectTransform.anchoredPosition = position;
        label.text = value;
        label.fontSize = size;
        label.color = new Color(0.90f, 0.94f, 0.90f);
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        return label;
    }

    public static void AddButton(RectTransform parent, string title, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var rect = Panel(parent, new Vector2(230, 49));
        rect.anchoredPosition = position;
        var image = rect.GetComponent<Image>();
        image.color = new Color(0.29f, 0.37f, 0.34f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Label(rect, title, 21, rect.sizeDelta, Vector2.zero);
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }
}

