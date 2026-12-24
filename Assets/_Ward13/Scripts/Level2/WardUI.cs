using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Ward13.Sound;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Everything in Ward 13 that takes over the screen: reading a paper, the locker keypad, looking closely at
    /// something and hiding. The player is frozen while it is open; E closes it. Being hit closes it too.
    /// </summary>
    public class WardUI : MonoBehaviour
    {
        static WardUI instance;
        public static WardUI Instance => instance ? instance : instance = FindFirstObjectByType<WardUI>();

        public TMP_FontAsset titleFont;        // same title font as the rest of the game
        public Sprite lockerDoor, lockerSide;  // what the player sees from inside a locker

        public bool IsOpen { get; private set; }

        GameObject paper, keypad, locker, fusePanel;
        FuseBox fuseBox;
        int chosen = -1;                       // the fuse picked first
        TextMeshProUGUI fuseRows, fuseClue, fuseMessage, codeClue;
        RectTransform door, side;
        TextMeshProUGUI paperTitle, paperText, keypadTitle, codeText, codeMessage, hint;
        CodeLock codeLock;
        string typed = "";
        float inputDelay;
        Action onClose;

        // looking out of a hiding locker
        const float hideFov = 72f, maxLookYaw = 80f;
        Transform hideView;
        float lookYaw, lookPitch, idleMouse, normalFov, lastDistance, statusTimer;
        Image darkness;
        readonly List<Renderer> hiddenBody = new List<Renderer>();

        void OnEnable() { PlayerHealth.Hurt += Hurt; PlayerHealth.Died += Died; }
        void OnDisable() { PlayerHealth.Hurt -= Hurt; PlayerHealth.Died -= Died; }

        // ------------------------------------------------------------ the four things it can show
        public void Read(string title, string text)
        {
            Open(paper, "[E]  wapas rakh do");
            paperTitle.text = title; paperText.text = text;
        }

        public void AskCode(CodeLock target)
        {
            Open(keypad, "4 number type karo     [Backspace]  mitao     [E]  wapas");
            codeLock = target; typed = ""; codeMessage.text = "";
            keypadTitle.text = target.title; codeClue.text = target.clue;
            ShowCode();
        }

        public void AskFuses(FuseBox target)
        {
            Open(fusePanel, "[1] [2] [3] [4]  fuse chuno     [Enter]  lever khencho     [E]  wapas");
            fuseBox = target; chosen = -1; fuseMessage.text = "";
            fuseClue.text = WardProgress.Instance.fuseNote.WasRead
                ? "<color=#F2C45C>NOTE:</color>  X-RAY ko WARD se 3 guna power chahiye.\nCORRIDOR ko SURGERY se aadhi power chahiye."
                : "Kaun sa fuse kahan lagega? Pehle Staff Room ke noticeboard ka note parho.";
            ShowFuses();
        }

        void ShowFuses()
        {
            string text = "";
            for (int i = 0; i < fuseBox.circuits.Length; i++)
            {
                string row = $"[{i + 1}]   {fuseBox.circuits[i]}<pos=68%>{fuseBox.Placed[i]} AMP";
                text += (i == chosen ? $"<color=#F2C45C>{row}</color>" : row) + "\n";
            }
            fuseRows.text = text;
        }

        /// <summary>First number: choose a fuse. Second number: the two fuses change places.</summary>
        void ChooseFuse(int circuit)
        {
            Sfx.Play("fuse_pickup", 0.5f);
            if (chosen < 0) { chosen = circuit; fuseMessage.text = $"{fuseBox.circuits[circuit]} ka fuse chuna. Ab doosra number dabao."; }
            else
            {
                if (chosen != circuit) { fuseBox.Swap(chosen, circuit); fuseMessage.text = $"{fuseBox.circuits[chosen]} aur {fuseBox.circuits[circuit]} ke fuse badal gaye."; }
                else fuseMessage.text = "";
                chosen = -1;
            }
            ShowFuses();
        }

        void PullLever()
        {
            chosen = -1; ShowFuses();
            if (fuseBox.TryPower()) { Close(true); return; }
            fuseMessage.text = fuseBox.WrongTries < 3
                ? $"SHORT CIRCUIT!  {fuseBox.RightOnes()} / 4 fuse sahi jagah hain."
                : AdamGuide.Voice("Surgery 20, Ward 5, Corridor 10, X-ray 15.");
        }

        public void LookAt(Transform view, string caption)
        {
            Open(null, caption + "\n[E]  wapas");
            TakeCamera(view);
        }

        public void Hide(Transform view, Action stepOut)
        {
            Open(locker, "[E]  bahar niklo");
            TakeCamera(view);
            onClose = stepOut;
            hideView = view; lookYaw = 0f; lookPitch = 0f; idleMouse = 0f; lastDistance = -1f; statusTimer = 0f;
            normalFov = Camera.main.fieldOfView;
            Camera.main.fieldOfView = hideFov;
        }

        // ------------------------------------------------------------ open / close
        void Open(GameObject panel, string hintText)
        {
            IsOpen = true;
            inputDelay = 0.25f;                 // the E that opened it must not close it
            if (panel) panel.SetActive(true);
            hint.text = hintText;
            hint.transform.parent.gameObject.SetActive(true);
            PlayerFreeze.Set(true);
        }

        void Close(bool unfreeze)
        {
            if (!IsOpen) return;
            IsOpen = false;
            foreach (GameObject panel in new[] { paper, keypad, locker, fusePanel, hint.transform.parent.gameObject }) panel.SetActive(false);
            if (hideView) { Camera.main.fieldOfView = normalFov; hideView = null; }
            foreach (Renderer r in hiddenBody) if (r) r.enabled = true;
            hiddenBody.Clear();
            fuseBox = null;
            Action done = onClose; onClose = null;
            done?.Invoke();
            if (unfreeze) StartCoroutine(Unfreeze());
        }

        IEnumerator Unfreeze()
        {
            yield return null;                  // so the same E press does not open it again
            PlayerFreeze.Set(false);
        }

        void Hurt() => Close(true);                     // hit while reading: put it away, he has to run
        void Died(EnemyAI enemy) => Close(false);       // CheckpointRespawn takes over from here

        /// <summary>Puts the camera somewhere else and hides the player's body, so he does not stand in the picture.</summary>
        void TakeCamera(Transform view)
        {
            Camera.main.transform.SetPositionAndRotation(view.position, view.rotation);
            foreach (Renderer r in PlayerStealth.Current.GetComponentsInChildren<Renderer>())
                if (r.enabled) { r.enabled = false; hiddenBody.Add(r); }
        }

        // ------------------------------------------------------------ hiding: look around, watch the enemy
        void LateUpdate()
        {
            if (!hideView || PauseMenu.IsPaused) return;
            EnemyAI enemy = EnemyAI.Active.Count > 0 ? EnemyAI.Active[0] : null;
            Vector3 toEnemy = enemy ? enemy.transform.position - hideView.position : Vector3.zero; toEnemy.y = 0f;
            float distance = enemy ? toEnemy.magnitude : 99f;

            // the mouse looks around; when it rests, the eyes follow the enemy if he is near
            Vector2 mouse = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
            idleMouse = mouse.sqrMagnitude > 1f ? 0f : idleMouse + Time.deltaTime;
            lookYaw += mouse.x * 0.12f; lookPitch = Mathf.Clamp(lookPitch - mouse.y * 0.12f, -25f, 30f);
            if (idleMouse > 0.8f && distance < 18f)
            {
                float wanted = Vector3.SignedAngle(hideView.forward, toEnemy, Vector3.up);
                lookYaw = Mathf.Lerp(lookYaw, wanted, 2.5f * Time.deltaTime);
                lookPitch = Mathf.Lerp(lookPitch, 4f, 2.5f * Time.deltaTime);
            }
            lookYaw = Mathf.Clamp(lookYaw, -maxLookYaw, maxLookYaw);
            Camera.main.transform.SetPositionAndRotation(hideView.position, hideView.rotation * Quaternion.Euler(lookPitch, lookYaw, 0f));

            // the door and the locker wall are close to the eye, so they move against the look; the player breathes
            float breath = Mathf.Sin(Time.time * 1.6f) * 5f;
            door.anchoredPosition = new Vector2(-lookYaw * 3.4f, breath + lookPitch * 5f);
            side.anchoredPosition = new Vector2(-lookYaw * 4.4f, breath * 1.4f + lookPitch * 6f);

            // the closer he is, the more the edges close in, with a heartbeat
            float fear = Mathf.InverseLerp(14f, 2f, distance);
            float beat = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Time.time * (4f + fear * 6f))), 6f);
            darkness.color = new Color(0.12f * fear, 0f, 0f, 0.3f + fear * (0.35f + 0.25f * beat));

            statusTimer -= Time.deltaTime;
            if (statusTimer > 0f) return;
            statusTimer = 2.5f;                 // he whispers calmly, not all the time
            hint.text = AdamGuide.Voice(Whisper(enemy, distance, lastDistance < 0f ? 0f : distance - lastDistance)) + "\n<size=80%>[E]  bahar niklo     [Mouse]  dekho</size>";
            lastDistance = distance;
        }

        /// <summary>What Adam whispers into the locker: where Dr. Hale is and what he does.</summary>
        static string Whisper(EnemyAI enemy, float distance, float change)
        {
            if (!enemy) return "Abhi koi nahi hai. Bahar aa jao.";
            bool outside = distance < 4.5f;
            if (enemy.IsChasing) return "Bahar mat nikalna! Woh tumhein hi dhoond raha hai.";
            if (enemy.IsInvestigating) return outside ? "Shhh… saans rok lo. Woh bilkul bahar khara hai." : "Woh aas paas dhoond raha hai. Hilna mat.";
            if (distance > 22f) return "Woh door chala gaya hai. Ab niklo, jaldi!";
            if (outside) return change > 0.1f ? "Guzar raha hai… awaz mat karna." : "Shhh… woh locker ke saamne hai.";
            if (change < -0.1f) return "Qadmon ki awaz… woh is taraf aa raha hai.";
            if (change > 0.1f) return "Guzar gaya. Thora sa aur ruko.";
            return "Woh ruk gaya hai. Abhi mat nikalna.";
        }

        // ------------------------------------------------------------ keys
        void Update()
        {
            if (!IsOpen || PauseMenu.IsPaused || Keyboard.current == null) return;
            if (inputDelay > 0f) { inputDelay -= Time.unscaledDeltaTime; return; }
            Keyboard keys = Keyboard.current;
            if (keys.eKey.wasPressedThisFrame) { Close(true); return; }
            if (fuseBox)
            {
                for (int i = 0; i < 4; i++)
                    if (keys[Key.Digit1 + i].wasPressedThisFrame || keys[Key.Numpad1 + i].wasPressedThisFrame) ChooseFuse(i);
                if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame) PullLever();
                return;
            }
            if (!keypad.activeSelf) return;

            if (keys.backspaceKey.wasPressedThisFrame && typed.Length > 0) { typed = typed.Substring(0, typed.Length - 1); ShowCode(); }
            for (int digit = 0; digit <= 9; digit++)
            {
                Key top = digit == 0 ? Key.Digit0 : Key.Digit1 + (digit - 1);
                Key pad = Key.Numpad0 + digit;
                if (keys[top].wasPressedThisFrame || keys[pad].wasPressedThisFrame) Type(digit);
            }
        }

        public void Type(int digit)
        {
            typed += digit;
            Sfx.Play("keypad_beep", 0.5f);
            codeMessage.text = "";
            if (typed.Length == 4)
            {
                if (codeLock.TryCode(typed)) { Close(true); return; }
                typed = "";
                codeMessage.text = codeLock.WrongTries < 3 ? "GHALAT CODE" : AdamGuide.Voice(codeLock.help);
            }
            ShowCode();
        }

        void ShowCode() => codeText.text = string.Join(" ", typed.PadRight(4, '_').ToCharArray());

        // ------------------------------------------------------------ building the canvas
        void Awake()
        {
            instance = this;
            WardUI ui = this; GameObject go = gameObject;
            var ink = new Color(0.12f, 0.10f, 0.08f);

            ui.paper = Panel(go.transform, "Paper", new Color(0.80f, 0.74f, 0.60f), new Vector2(0.33f, 0.14f), new Vector2(0.67f, 0.94f));
            ui.paperTitle = Label(ui.paper.transform, 40, ink, TextAlignmentOptions.Top, new Vector2(0.06f, 0.80f), new Vector2(0.94f, 0.94f));
            ui.paperText = Label(ui.paper.transform, 32, ink, TextAlignmentOptions.TopLeft, new Vector2(0.10f, 0.06f), new Vector2(0.92f, 0.79f));

            ui.keypad = Panel(go.transform, "Keypad", new Color(0.05f, 0.06f, 0.07f, 0.94f), new Vector2(0.33f, 0.28f), new Vector2(0.67f, 0.76f));
            keypadTitle = Label(ui.keypad.transform, 34, new Color(0.95f, 0.77f, 0.36f), TextAlignmentOptions.Center, new Vector2(0, 0.80f), new Vector2(1, 0.96f));
            ui.codeText = Label(ui.keypad.transform, 90, Color.white, TextAlignmentOptions.Center, new Vector2(0, 0.26f), new Vector2(1, 0.54f));
            ui.codeClue = Label(ui.keypad.transform, 28, new Color(0.85f, 0.85f, 0.8f), TextAlignmentOptions.Center, new Vector2(0.05f, 0.54f), new Vector2(0.95f, 0.80f));
            ui.codeMessage = Label(ui.keypad.transform, 30, new Color(0.9f, 0.2f, 0.15f), TextAlignmentOptions.Center, new Vector2(0, 0.06f), new Vector2(1, 0.26f));

            fusePanel = Panel(go.transform, "Fuse box", new Color(0.05f, 0.06f, 0.07f, 0.95f), new Vector2(0.29f, 0.15f), new Vector2(0.71f, 0.90f));
            TextMeshProUGUI fuseTitle = Label(fusePanel.transform, 38, new Color(0.95f, 0.77f, 0.36f), TextAlignmentOptions.Center, new Vector2(0, 0.88f), new Vector2(1, 0.98f));
            fuseTitle.text = "FUSE BOX";
            Label(fusePanel.transform, 28, Color.white, TextAlignmentOptions.Center, new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.88f)).text =
                "Har circuit mein sahi fuse lagao.\n<b>Do number dabao</b>: un dono ke fuse aapas mein badal jayen ge.";
            fuseRows = Label(fusePanel.transform, 40, Color.white, TextAlignmentOptions.Left, new Vector2(0.14f, 0.34f), new Vector2(0.90f, 0.71f));
            fuseClue = Label(fusePanel.transform, 26, new Color(0.85f, 0.85f, 0.8f), TextAlignmentOptions.Center, new Vector2(0.04f, 0.17f), new Vector2(0.96f, 0.33f));
            fuseMessage = Label(fusePanel.transform, 28, new Color(1f, 0.45f, 0.35f), TextAlignmentOptions.Center, new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.16f));

            ui.locker = new GameObject("Locker view", typeof(RectTransform));
            Stretch((RectTransform)ui.locker.transform, go.transform, Vector2.zero, Vector2.one);
            ui.darkness = Panel(ui.locker.transform, "Darkness", Color.black, Vector2.zero, Vector2.one).GetComponent<Image>();
            ui.darkness.sprite = Edges();
            ui.side = Picture(ui.locker.transform, "Locker side", lockerSide, new Vector2(-0.35f, -0.12f), new Vector2(0.2f, 1.12f));
            ui.door = Picture(ui.locker.transform, "Locker door", lockerDoor, new Vector2(0.60f, -0.12f), new Vector2(1.24f, 1.12f));

            var strip = Panel(go.transform, "Hint", new Color(0, 0, 0, 0.6f), new Vector2(0.24f, 0.02f), new Vector2(0.76f, 0.11f));
            ui.hint = Label(strip.transform, 26, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            foreach (GameObject g in new[] { ui.paper, ui.keypad, ui.locker, fusePanel, strip }) g.SetActive(false);
            if (titleFont) { paperTitle.font = titleFont; keypadTitle.font = titleFont; fuseTitle.font = titleFont; }
        }

        /// <summary>A round soft hole: clear in the middle, dark at the edges.</summary>
        static Sprite Edges()
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = new Vector2(x / (n - 1f) * 2f - 1f, y / (n - 1f) * 2f - 1f).magnitude;
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.25f, d))));
                }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one * 0.5f);
        }

        static void Stretch(RectTransform rt, Transform parent, Vector2 min, Vector2 max)
        {
            rt.SetParent(parent, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        static RectTransform Picture(Transform parent, string name, Sprite sprite, Vector2 min, Vector2 max)
        {
            GameObject go = Panel(parent, name, Color.white, min, max);
            go.GetComponent<Image>().sprite = sprite;
            return (RectTransform)go.transform;
        }

        static GameObject Panel(Transform parent, string name, Color color, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            Stretch((RectTransform)go.transform, parent, min, max);
            var image = go.GetComponent<Image>();
            image.color = color; image.raycastTarget = false;
            return go;
        }

        static TextMeshProUGUI Label(Transform parent, float size, Color color, TextAlignmentOptions align, Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            Stretch((RectTransform)go.transform, parent, min, max);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.fontSize = size; t.color = color; t.alignment = align; t.raycastTarget = false;
            return t;
        }
    }
}
