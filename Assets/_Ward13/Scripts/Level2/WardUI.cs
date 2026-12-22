using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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
        public static WardUI Instance => instance ? instance : instance = Build();

        public bool IsOpen { get; private set; }

        GameObject paper, keypad, slats;
        TextMeshProUGUI paperTitle, paperText, codeText, codeMessage, hint;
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
            Open(paper, "[E]  put it back");
            paperTitle.text = title; paperText.text = text;
        }

        public void AskCode(CodeLock target)
        {
            Open(keypad, "Type 4 numbers     [Backspace]  delete     [E]  leave");
            codeLock = target; typed = ""; codeMessage.text = "";
            ShowCode();
        }

        public void LookAt(Transform view, string caption)
        {
            Open(null, caption + "\n[E]  step back");
            TakeCamera(view);
        }

        public void Hide(Transform view, Action stepOut)
        {
            Open(slats, "[E]  step out");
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
            foreach (GameObject panel in new[] { paper, keypad, slats, hint.transform.parent.gameObject }) panel.SetActive(false);
            if (hideView) { Camera.main.fieldOfView = normalFov; hideView = null; }
            foreach (Renderer r in hiddenBody) if (r) r.enabled = true;
            hiddenBody.Clear();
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

            // the closer he is, the more the edges close in, with a heartbeat
            float fear = Mathf.InverseLerp(14f, 2f, distance);
            float beat = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Time.time * (4f + fear * 6f))), 6f);
            darkness.color = new Color(0.12f * fear, 0f, 0f, 0.55f + fear * (0.25f + 0.2f * beat));

            statusTimer -= Time.deltaTime;
            if (statusTimer > 0f) return;
            statusTimer = 0.5f;
            hint.text = Status(enemy, distance, distance - lastDistance) + "\n[E]  step out     [Mouse]  look around";
            lastDistance = distance;
        }

        static string Status(EnemyAI enemy, float distance, float change)
        {
            if (!enemy) return "It is quiet. Nobody is here.";
            string where = distance < 5f ? "right outside" : distance < 14f ? "close by" : "further away";
            if (enemy.IsChasing) return "He is hunting you. Stay inside!";
            if (enemy.IsInvestigating) return $"He is searching for you, {where}.";
            if (distance > 25f) return "He is far away. It is safe to go.";
            if (change < -0.1f) return $"His steps are coming closer. He is {where}.";
            if (change > 0.1f) return $"He is walking away. He is {where}.";
            return $"He is standing still, {where}.";
        }

        // ------------------------------------------------------------ keys
        void Update()
        {
            if (!IsOpen || PauseMenu.IsPaused || Keyboard.current == null) return;
            if (inputDelay > 0f) { inputDelay -= Time.unscaledDeltaTime; return; }
            Keyboard keys = Keyboard.current;
            if (keys.eKey.wasPressedThisFrame) { Close(true); return; }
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
            codeMessage.text = "";
            if (typed.Length == 4)
            {
                if (codeLock.TryCode(typed)) { Close(true); return; }
                typed = "";
                codeMessage.text = "WRONG CODE";
            }
            ShowCode();
        }

        void ShowCode() => codeText.text = string.Join(" ", typed.PadRight(4, '_').ToCharArray());

        // ------------------------------------------------------------ building the canvas
        static WardUI Build()
        {
            var go = new GameObject("UI_Ward13", typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 30;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = 0.5f;
            var ui = go.AddComponent<WardUI>();
            var ink = new Color(0.12f, 0.10f, 0.08f);

            ui.paper = Panel(go.transform, "Paper", new Color(0.80f, 0.74f, 0.60f), new Vector2(0.33f, 0.14f), new Vector2(0.67f, 0.94f));
            ui.paperTitle = Label(ui.paper.transform, 40, ink, TextAlignmentOptions.Top, new Vector2(0.06f, 0.80f), new Vector2(0.94f, 0.94f));
            ui.paperText = Label(ui.paper.transform, 32, ink, TextAlignmentOptions.TopLeft, new Vector2(0.10f, 0.06f), new Vector2(0.92f, 0.79f));

            ui.keypad = Panel(go.transform, "Keypad", new Color(0.05f, 0.06f, 0.07f, 0.94f), new Vector2(0.37f, 0.34f), new Vector2(0.63f, 0.70f));
            Label(ui.keypad.transform, 34, new Color(0.95f, 0.77f, 0.36f), TextAlignmentOptions.Center, new Vector2(0, 0.74f), new Vector2(1, 0.96f)).text = "LOCKER 13";
            ui.codeText = Label(ui.keypad.transform, 90, Color.white, TextAlignmentOptions.Center, new Vector2(0, 0.28f), new Vector2(1, 0.74f));
            ui.codeMessage = Label(ui.keypad.transform, 30, new Color(0.9f, 0.2f, 0.15f), TextAlignmentOptions.Center, new Vector2(0, 0.06f), new Vector2(1, 0.26f));

            ui.slats = new GameObject("Locker slats", typeof(RectTransform));
            Stretch((RectTransform)ui.slats.transform, go.transform, Vector2.zero, Vector2.one);
            ui.darkness = Panel(ui.slats.transform, "Darkness", Color.black, Vector2.zero, Vector2.one).GetComponent<Image>();
            ui.darkness.sprite = Edges();
            for (int i = 0; i < 4; i++) Panel(ui.slats.transform, "Slat", new Color(0.015f, 0.018f, 0.018f, 0.96f), new Vector2(0, 0.16f + i * 0.22f), new Vector2(1, 0.185f + i * 0.22f));

            var strip = Panel(go.transform, "Hint", new Color(0, 0, 0, 0.6f), new Vector2(0.24f, 0.02f), new Vector2(0.76f, 0.11f));
            ui.hint = Label(strip.transform, 26, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.one);
            foreach (GameObject g in new[] { ui.paper, ui.keypad, ui.slats, strip }) g.SetActive(false);
            return ui;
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
