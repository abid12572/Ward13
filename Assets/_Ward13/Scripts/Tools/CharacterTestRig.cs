using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only: lets you play as any rigged character in the Character Test scene.
    /// WASD move, Shift run, C crouch, mouse orbit, scroll zoom, Tab / 1-9 / 0 switch, N wander, R reset.
    /// Uses the new Input System directly (the project has the old Input Manager turned off).
    /// </summary>
    public class CharacterTestRig : MonoBehaviour
    {
        public List<TestCharacterMover> characters = new List<TestCharacterMover>();
        public Camera cam;

        [Header("Camera")]
        public float distance = 4f;
        public float minDistance = 1.5f, maxDistance = 12f;
        public float mouseSensitivity = 0.15f;
        public Vector3 lookOffset = new Vector3(0.4f, 1.5f, 0f);

        int _current;
        float _yaw, _pitch = 12f;
        bool _wanderAll, _showHelp = true;
        GUIStyle _label, _box;

        void Start()
        {
            if (cam == null) cam = Camera.main;
            characters.RemoveAll(c => c == null);
            for (int i = 0; i < characters.Count; i++) characters[i].SetControlled(false);
            if (characters.Count > 0)
            {
                Select(0);
                _yaw = characters[0].transform.eulerAngles.y;
            }
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Select(int index)
        {
            if (characters.Count == 0) return;
            characters[_current].SetControlled(false);
            characters[_current].wander = _wanderAll;
            _current = (index + characters.Count) % characters.Count;
            characters[_current].wander = false;
            characters[_current].SetControlled(true);
        }

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || characters.Count == 0) return;

            // Switch character
            if (kb.tabKey.wasPressedThisFrame) Select(_current + (kb.shiftKey.isPressed ? -1 : 1));
            Key[] numberKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9, Key.Digit0, Key.Minus };
            for (int i = 0; i < numberKeys.Length && i < characters.Count; i++)
                if (kb[numberKeys[i]].wasPressedThisFrame) Select(i);

            // Toggles
            if (kb.nKey.wasPressedThisFrame)
            {
                _wanderAll = !_wanderAll;
                for (int i = 0; i < characters.Count; i++) if (i != _current) characters[i].wander = _wanderAll;
            }
            if (kb.cKey.wasPressedThisFrame) characters[_current].ToggleCrouch();
            if (kb.eKey.wasPressedThisFrame) characters[_current].PlayAction(1);   // pick up from the floor
            if (kb.fKey.wasPressedThisFrame) characters[_current].PlayAction(2);   // reach out / open a door
            if (kb.hKey.wasPressedThisFrame) _showHelp = !_showHelp;
            if (kb.rKey.wasPressedThisFrame) ResetAll();
            if (kb.escapeKey.wasPressedThisFrame)
            {
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = locked;
            }

            // Camera orbit
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 d = mouse.delta.ReadValue();
                _yaw += d.x * mouseSensitivity;
                _pitch = Mathf.Clamp(_pitch - d.y * mouseSensitivity, -30f, 70f);
            }
            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f) distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * 0.5f, minDistance, maxDistance);
            }

            // Movement relative to camera
            Vector2 move = Vector2.zero;
            if (kb.wKey.isPressed) move.y += 1f;
            if (kb.sKey.isPressed) move.y -= 1f;
            if (kb.dKey.isPressed) move.x += 1f;
            if (kb.aKey.isPressed) move.x -= 1f;
            Quaternion yawRot = Quaternion.Euler(0f, _yaw, 0f);
            Vector3 worldDir = yawRot * new Vector3(move.x, 0f, move.y);
            characters[_current].Drive(worldDir, kb.leftShiftKey.isPressed);
        }

        void LateUpdate()
        {
            if (cam == null || characters.Count == 0) return;
            Transform target = characters[_current].transform;
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * lookOffset.y;
            Vector3 desired = pivot + rot * new Vector3(lookOffset.x, 0f, -distance);

            // Keep the camera out of walls and hills
            if (Physics.SphereCast(pivot, 0.2f, (desired - pivot).normalized, out RaycastHit hit,
                    Vector3.Distance(pivot, desired), ~0, QueryTriggerInteraction.Ignore) &&
                !hit.transform.IsChildOf(target))
                desired = hit.point + hit.normal * 0.2f;

            cam.transform.SetPositionAndRotation(desired, rot);
        }

        void ResetAll()
        {
            foreach (var c in characters)
            {
                var cc = c.GetComponent<CharacterController>();
                cc.enabled = false;
                c.transform.position = c.home;
                cc.enabled = true;
            }
        }

        void OnGUI()
        {
            if (_label == null)
            {
                _label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold };
                _label.normal.textColor = Color.white;
                _box = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 14, padding = new RectOffset(10, 10, 8, 8) };
                _box.normal.textColor = Color.white;
            }

            // Name tags above heads
            if (cam != null)
            {
                for (int i = 0; i < characters.Count; i++)
                {
                    var c = characters[i];
                    var cc = c.GetComponent<CharacterController>();
                    Vector3 head = c.transform.position + Vector3.up * (cc.height + 0.25f);
                    Vector3 sp = cam.WorldToScreenPoint(head);
                    if (sp.z < 0f || sp.z > 30f) continue;
                    string tag = $"{(i < 10 ? ((i + 1) % 10).ToString() : "-")}  {c.displayName}";
                    _label.normal.textColor = i == _current ? new Color(1f, 0.85f, 0.2f) : Color.white;
                    GUI.Label(new Rect(sp.x - 100f, Screen.height - sp.y - 12f, 200f, 24f), tag, _label);
                }
            }

            string now = characters.Count > 0 ? characters[_current].displayName : "-";
            string help = _showHelp
                ? $"Playing as: {now}\n\n" +
                  "WASD  move      Shift  run      C  crouch\n" +
                  "E  pick up from the floor      F  reach / open door\n" +
                  "Mouse  camera   Scroll  zoom\n" +
                  "Tab / Shift+Tab  next / previous character\n" +
                  "1-9, 0, -  pick a character\n" +
                  $"N  others wander ({(_wanderAll ? "ON" : "OFF")})     R  reset positions\n" +
                  "Esc  free mouse      H  hide this help"
                : $"Playing as: {now}   (H for help)";
            GUI.Box(new Rect(12f, 12f, _showHelp ? 400f : 280f, _showHelp ? 170f : 30f), help, _box);
        }
    }
}
