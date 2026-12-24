using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Ward13.AI;
using Ward13.Characters;
using Ward13.Sound;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// The last cutscene, played by the real characters in the real corridor (WardExit starts it):
    /// 1. The doors open, the player walks into the light.      2. He looks back: Adam stands there.
    /// 3. The lamps flicker: all 27 patients stand behind Adam.  4. The lamps go out row by row, Adam is the last.
    /// 5. The player leaves and the doors close.                 6. In the dark Dr. Hale is standing at the door.
    /// Space, Enter or Esc skips it. All lines and times can be changed here.
    /// </summary>
    public class WardEnding : MonoBehaviour
    {
        public static bool Playing { get; private set; }

        public int patients = 26;                        // behind Adam, so 27 with him
        public float rowDistance = 1.05f;
        public string lookBackLine = "Adam…?";
        public string adamLine = "Hum sattaees thay.";
        public string lastLine = "Hamein bhool mat jana.";

        const float AdamZ = 136.4f;

        class Row { public readonly List<GameObject> people = new List<GameObject>(); public Light lamp; }

        readonly List<Row> rows = new List<Row>();
        WardExit exit;
        Transform player, cam, screen;
        Animator walker;
        GameObject adam, hale;
        Light daylight, front;
        TextMeshProUGUI subtitle;
        Image dark;
        float doorsOpen;                                 // 0 closed, 1 open
        Vector3[] leftClosed, rightClosed;
        bool skip, done;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetFlag() => Playing = false;

        /// <summary>Plays the scene. The screen is black when it ends.</summary>
        public static IEnumerator Play(WardExit exit)
        {
            var scene = new GameObject("Ending Cutscene").AddComponent<WardEnding>();
            scene.exit = exit;
            Playing = true;
            scene.BuildScreen();                         // black until the first picture
            yield return null; yield return null;        // the last conversation gives the controls back first
            PlayerFreeze.Set(true);
            scene.Prepare();
            scene.StartCoroutine(scene.Story());
            while (!scene.done && !scene.skip) yield return null;
            scene.StopAllCoroutines();
            scene.dark.color = Color.black;
            scene.subtitle.text = "";
            Playing = false;
        }

        void OnDestroy() => Playing = false;

        void Update()
        {
            Keyboard keys = Keyboard.current;
            if (Playing && player && keys != null && (keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)) skip = true;
        }

        // ------------------------------------------------------------ the story
        IEnumerator Story()
        {
            // 1. Out into the light
            Put(player, 0f, 138.2f, 0f);
            Shot(new Vector3(.75f, 1.15f, 134.6f), new Vector3(0f, 1.35f, 142f), 42f);
            StartCoroutine(Fade(1f, 0f, 1f));
            exit.statusLight.sharedMaterial = exit.greenLight;
            yield return new WaitForSeconds(.8f);
            Sfx.Play("exit_door", .9f);
            StartCoroutine(MoveCamera(new Vector3(.45f, 1.2f, 135.6f), new Vector3(0f, 1.35f, 142f), 6f));
            yield return Doors(1f, 2.2f);
            yield return Walk(140.9f, 1.25f);

            // 2. He stops and looks back
            Shot(new Vector3(.62f, 1.62f, 142.9f), new Vector3(-.05f, 1.42f, 140.9f), 34f);
            yield return new WaitForSeconds(.7f);
            yield return Turn(180f, 1.3f);
            Say("{player}", lookBackLine);
            yield return new WaitForSeconds(1.6f);

            // 3. Adam, then everybody
            front.enabled = true;
            adam.SetActive(true);
            Shot(new Vector3(.58f, 1.62f, 141.95f), new Vector3(.05f, 1.2f, 135f), 40f);
            StartCoroutine(MoveCamera(new Vector3(.45f, 1.58f, 141.6f), new Vector3(.02f, 1.2f, 135f), 9f));
            Sfx.Play("adam_appear", .6f);
            yield return new WaitForSeconds(2.2f);
            yield return Flicker();
            yield return new WaitForSeconds(1.2f);
            Say("Adam", adamLine);
            yield return new WaitForSeconds(3.2f);
            Say("", "");

            // 4. The lamps go out, from the back to the front
            Shot(new Vector3(0f, 1.75f, 139.4f), new Vector3(0f, 1.3f, 133f), 44f);
            StartCoroutine(MoveCamera(new Vector3(0f, 1.6f, 138.6f), new Vector3(0f, 1.38f, 134f), 7f));
            yield return new WaitForSeconds(1f);
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                Sfx.Play("breaker_switch", .8f);
                Show(rows[i], false);
                yield return new WaitForSeconds(.62f);
            }
            Shot(new Vector3(.12f, 1.52f, 137.75f), new Vector3(0f, 1.5f, AdamZ), 34f);
            Say("Adam", lastLine);
            yield return new WaitForSeconds(3f);
            Say("", "");
            Sfx.Play("breaker_switch", .9f);
            front.enabled = false;
            adam.SetActive(false);
            yield return new WaitForSeconds(1.1f);

            // 5. The player leaves, the doors close
            Put(player, 0f, 140.9f, 180f);
            Shot(new Vector3(-.5f, 1.3f, 136.2f), new Vector3(0f, 1.3f, 142f), 40f);
            yield return new WaitForSeconds(.6f);
            yield return Turn(0f, 1.1f);
            yield return Walk(143f, 1.25f);
            foreach (Renderer r in player.GetComponentsInChildren<Renderer>()) r.enabled = false;       // he is gone in the light
            Sfx.Play("exit_door", .9f);
            yield return Doors(0f, 2f);
            daylight.enabled = false;
            yield return new WaitForSeconds(1.6f);

            // 6. He was right behind him
            hale.SetActive(true);
            front.transform.position = new Vector3(.9f, 2.3f, 141.2f);
            front.color = new Color(1f, .16f, .1f); front.intensity = 7f; front.range = 5f;
            Shot(new Vector3(.25f, 1.62f, 138.9f), new Vector3(0f, 1.55f, 141f), 36f);
            for (int i = 0; i < 3; i++)
            {
                front.enabled = true;
                yield return new WaitForSeconds(i == 2 ? 1.1f : .09f);
                front.enabled = false;
                yield return new WaitForSeconds(i == 0 ? .5f : .12f);
            }
            hale.transform.rotation = Quaternion.Euler(0f, 180f, 0f);        // now he looks at us
            Shot(new Vector3(.08f, 1.68f, 140.05f), new Vector3(0f, 1.69f, 141.2f), 32f);
            front.transform.position = new Vector3(.5f, 2.1f, 140.2f);
            front.enabled = true;
            Sfx.Play("hale_spot", .9f);
            yield return new WaitForSeconds(.75f);
            dark.color = Color.black;
            yield return new WaitForSeconds(1.6f);
            done = true;
        }

        // ------------------------------------------------------------ getting everything ready
        void Prepare()
        {
            cam = Camera.main.transform;
            player = PlayerStealth.Current.transform;
            walker = player.GetComponentInChildren<Animator>();
            walker.SetBool("Talk", false);
            Pause(player.GetComponent<PlayableCharacterAnimator>());
            Pause(player.GetComponent<ThirdPersonMovement>());
            Pause(player.GetComponent<CharacterController>());
            Pause(cam.GetComponent<ThirdPersonCamera>());
            leftClosed = exit.leftDoor.Select(t => t.position).ToArray();
            rightClosed = exit.rightDoor.Select(t => t.position).ToArray();

            // Only the lamps of the scene are on in this part of the corridor.
            foreach (Light lamp in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (lamp.type == LightType.Directional || lamp.transform.position.z < 119f) continue;
                if (lamp.TryGetComponent(out FlickerLight flicker)) Pause(flicker);
                lamp.enabled = false;
            }

            // The morning light behind the door: a white wall and a strong lamp.
            var glow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glow.name = "Morning light";
            glow.transform.SetParent(transform, false);
            glow.transform.position = new Vector3(0f, 1.6f, 143.6f);
            glow.transform.localScale = new Vector3(9.4f, 3.4f, 1f);
            Destroy(glow.GetComponent<Collider>());
            glow.GetComponent<Renderer>().sharedMaterial = Resources.Load<Material>("W13_MorningLight");
            daylight = Lamp("Daylight", new Vector3(0f, 2f, 143.2f), new Color(1f, .95f, .84f), 45f, 14f);
            front = Lamp("Lamp Adam", new Vector3(.7f, 2.5f, AdamZ + 1.3f), new Color(.75f, 1f, .88f), 9f, 5f);
            front.enabled = false;

            // Adam and the other 26. Every copy is a little different in size, pose and direction.
            Animator original = FindFirstObjectByType<WardIntro>().adamAnimator;
            adam = Person(original.gameObject, 0f, AdamZ, 0f, 1f);
            for (int i = 0; i < patients; i++)
            {
                int inRow = i % 4, row = i / 4;
                if (inRow == 0) rows.Add(new Row { lamp = Lamp("Lamp row " + (row + 1), new Vector3(0f, 2.7f, AdamZ - (row + .55f) * rowDistance), new Color(.7f, .95f, .85f), 5f, 3.4f) });
                float x = (inRow - 1.5f) * .86f + (row % 2 == 0 ? .1f : -.1f) + Random.Range(-.08f, .08f);
                float z = AdamZ - (row + 1) * rowDistance + Random.Range(-.12f, .12f);
                rows[row].people.Add(Person(original.gameObject, x, z, Random.Range(-14f, 14f), Random.Range(.86f, 1.05f)));
            }
            foreach (Row row in rows) Show(row, false);
            adam.SetActive(false);

            EnemyAI brain = FindObjectsByType<EnemyAI>(FindObjectsInactive.Include, FindObjectsSortMode.None)[0];
            hale = Person(brain.animator.gameObject, 0f, 141.3f, 0f, 1f);
            hale.SetActive(false);
        }

        GameObject Person(GameObject model, float x, float z, float angle, float size)
        {
            GameObject copy = Instantiate(model, new Vector3(x, 0f, z), Quaternion.Euler(0f, angle, 0f), transform);
            copy.SetActive(true);
            copy.transform.localScale = model.transform.lossyScale * size;
            foreach (Renderer r in copy.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
            foreach (Collider c in copy.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            Animator body = copy.GetComponent<Animator>();
            body.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.speed = Random.Range(.7f, 1f);
            body.Play(0, 0, Random.value);
            return copy;
        }

        Light Lamp(string label, Vector3 place, Color color, float intensity, float range)
        {
            var lamp = new GameObject(label).AddComponent<Light>();
            lamp.transform.SetParent(transform, false);
            lamp.transform.position = place;
            lamp.type = LightType.Point; lamp.color = color; lamp.intensity = intensity; lamp.range = range;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static void Pause(Behaviour b) { if (b) b.enabled = false; }
        static void Pause(Collider c) { if (c) c.enabled = false; }

        // ------------------------------------------------------------ small steps
        static void Show(Row row, bool on)
        {
            row.lamp.enabled = on;
            foreach (GameObject p in row.people) p.SetActive(on);
        }

        IEnumerator Flicker()
        {
            Sfx.Play("lamp_flicker", .8f);
            foreach (float seconds in new[] { .07f, .1f, .45f })
            {
                front.enabled = false;
                yield return new WaitForSeconds(seconds);
                front.enabled = true;
                if (seconds > .3f) foreach (Row row in rows) Show(row, true);
                yield return new WaitForSeconds(.08f);
            }
        }

        static void Put(Transform who, float x, float z, float angle) =>
            who.SetPositionAndRotation(new Vector3(x, who.position.y, z), Quaternion.Euler(0f, angle, 0f));

        IEnumerator Walk(float toZ, float speed)
        {
            while (player.position.z < toZ)
            {
                walker.SetFloat("Speed", PlayableCharacterAnimator.RefWalk * speed / 1.5f, .15f, Time.deltaTime);
                player.position += Vector3.forward * speed * Time.deltaTime;
                yield return null;
            }
            StartCoroutine(StandStill());
        }

        IEnumerator StandStill()
        {
            for (float t = 0f; t < .6f; t += Time.deltaTime) { walker.SetFloat("Speed", 0f, .12f, Time.deltaTime); yield return null; }
            walker.SetFloat("Speed", 0f);
        }

        IEnumerator Turn(float angle, float seconds)
        {
            Quaternion from = player.rotation, to = Quaternion.Euler(0f, angle, 0f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                player.rotation = Quaternion.Slerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            player.rotation = to;
        }

        IEnumerator Doors(float open, float seconds)
        {
            float from = doorsOpen;
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                SetDoors(Mathf.Lerp(from, open, Mathf.SmoothStep(0f, 1f, t)));
                yield return null;
            }
            SetDoors(open);
        }

        void SetDoors(float open)
        {
            doorsOpen = open;
            for (int i = 0; i < leftClosed.Length; i++) exit.leftDoor[i].position = leftClosed[i] + Vector3.left * 1.05f * open;
            for (int i = 0; i < rightClosed.Length; i++) exit.rightDoor[i].position = rightClosed[i] + Vector3.right * 1.05f * open;
        }

        // ------------------------------------------------------------ camera and screen
        Coroutine move;

        void Shot(Vector3 from, Vector3 lookAt, float zoom)
        {
            if (move != null) StopCoroutine(move);
            cam.SetPositionAndRotation(from, Quaternion.LookRotation(lookAt - from));
            cam.GetComponent<Camera>().fieldOfView = zoom;
        }

        IEnumerator MoveCamera(Vector3 to, Vector3 lookAt, float seconds)
        {
            if (move != null) StopCoroutine(move);
            yield return move = StartCoroutine(Glide(to, lookAt, seconds));
        }

        IEnumerator Glide(Vector3 to, Vector3 lookAt, float seconds)
        {
            Vector3 from = cam.position; Quaternion start = cam.rotation, end = Quaternion.LookRotation(lookAt - to);
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                cam.SetPositionAndRotation(Vector3.Lerp(from, to, k), Quaternion.Slerp(start, end, k));
                yield return null;
            }
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds) { dark.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t)); yield return null; }
            dark.color = new Color(0f, 0f, 0f, to);
        }

        void Say(string who, string text)
        {
            if (who == "Adam") subtitle.text = AdamGuide.Voice(text);
            else subtitle.text = who == "" ? "" : "<color=#E0B36A>" + PlayerFreeze.PlayerName + ":</color>  " + text;
        }

        void BuildScreen()
        {
            screen = new GameObject("Screen", typeof(RectTransform)).transform;            // its own object: a canvas scales its children
            screen.SetParent(transform, false);
            var canvas = screen.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31000;                 // above the game, below the end card
            var scaler = screen.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            Box("Bar top", 0f, .89f, 1f, 1f);            // cinema bars
            Box("Bar bottom", 0f, 0f, 1f, .11f);
            dark = Box("Dark", 0f, 0f, 1f, 1f);
            subtitle = Label("Subtitle", 40, TextAlignmentOptions.Center, .15f, .015f, .85f, .1f);
            TextMeshProUGUI hint = Label("Skip", 24, TextAlignmentOptions.Right, .86f, .015f, .98f, .1f);
            hint.text = "[SPACE]  skip";
            hint.color = new Color(1f, 1f, 1f, .5f);
        }

        T Stretch<T>(string label, float x0, float y0, float x1, float y1) where T : Component
        {
            var part = new GameObject(label, typeof(RectTransform)).AddComponent<T>();
            var rect = (RectTransform)part.transform;
            rect.SetParent(screen, false);
            rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return part;
        }

        Image Box(string label, float x0, float y0, float x1, float y1)
        {
            Image image = Stretch<Image>(label, x0, y0, x1, y1);
            image.color = Color.black;
            image.raycastTarget = false;
            return image;
        }

        TextMeshProUGUI Label(string label, float size, TextAlignmentOptions align, float x0, float y0, float x1, float y1)
        {
            TextMeshProUGUI text = Stretch<TextMeshProUGUI>(label, x0, y0, x1, y1);
            text.fontSize = size;
            text.alignment = align;
            text.raycastTarget = false;
            return text;
        }
    }
}
