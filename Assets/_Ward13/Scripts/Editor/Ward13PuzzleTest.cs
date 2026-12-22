#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Level2;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>Plays all Ward 13 puzzles by itself, from the first fuse to the ending. Results: CharacterWork/ward13_shots/puzzletest.txt</summary>
    static class Ward13PuzzleTest
    {
        const string Key = "W13_PuzzleTest";
        static IEnumerator<bool> test;
        static StringBuilder log;

        [MenuItem("Ward 13/Tools/Play Test Puzzles (automatic)")]
        static void Run() { SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode(); }

        [InitializeOnLoadMethod]
        static void Hook() => EditorApplication.update += () =>
        {
            if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying) return;
            if (test == null) { log = new StringBuilder(); Application.logMessageReceived += (m, st, t) => { if (t != LogType.Log) log.AppendLine($"[{t}] {m.Split('\n')[0]}"); }; test = Steps(); }
            bool more; try { more = test.MoveNext(); } catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); more = false; }
            if (more) return;
            test = null; Application.runInBackground = false; SessionState.SetBool(Key, false);
            File.WriteAllText(Path.Combine(Ward13Level2Check.Dir, "puzzletest.txt"), log.ToString());
            EditorApplication.ExitPlaymode();
        };

        static CharacterController body;
        static PlayerInteraction hands;
        static readonly MethodInfo find = typeof(PlayerInteraction).GetMethod("FindNearbyInteractable", BindingFlags.NonPublic | BindingFlags.Instance);

        static void Check(string what, bool ok, string more = "") => log.AppendLine($"{(ok ? "PASS" : "FAIL")}  {what}  {more}");

        /// <summary>Stands the player on a walkable spot next to the object, facing it, and asks the real "Press E" code what it finds.</summary>
        static bool Reach(MonoBehaviour target, Vector3 centre)
        {
            var path = new NavMeshPath(); NavMesh.SamplePosition(new Vector3(0, 0, 1.6f), out var start, 2, NavMesh.AllAreas);
            foreach (float distance in new[] { .8f, 1.1f, 1.4f, 1.7f })
                for (int a = 0; a < 360; a += 20)
                {
                    var p = centre + Quaternion.Euler(0, a, 0) * Vector3.forward * distance; p.y = 0;
                    if (!NavMesh.SamplePosition(p, out var hit, .15f, NavMesh.AllAreas) || hit.position.y > .25f) continue;
                    if (!NavMesh.CalculatePath(start.position, hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) continue;
                    var look = centre - hit.position; look.y = 0;
                    body.enabled = false;
                    body.transform.SetPositionAndRotation(new Vector3(hit.position.x, .93f, hit.position.z), Quaternion.LookRotation(look));
                    body.enabled = true;
                    Physics.SyncTransforms();
                    if (ReferenceEquals(find.Invoke(hands, null), target)) return true;
                }
            return false;
        }

        static void Shot(string file, bool ui = false)
        {
            if (ui) ScreenCapture.CaptureScreenshot(Path.Combine(Ward13Level2Check.Dir, file + ".png"));
            else Ward13Level2Check.Save(Camera.main, 960, 540, file);
        }

        static void Shot(string file, Vector3 eye, Vector3 look)
        {
            var c = Camera.main.transform; var p = c.position; var r = c.rotation;
            c.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye)); Shot(file); c.SetPositionAndRotation(p, r);
        }

        static IEnumerator<bool> Steps()
        {
            Application.runInBackground = true;
            float t = Time.time; bool Wait(float s) => Time.time - t < s;
            while (Wait(3)) yield return true;
            hands = Object.FindFirstObjectByType<PlayerInteraction>(); body = hands.GetComponent<CharacterController>();
            hands.GetComponent<ThirdPersonMovement>().enabled = false;
            var hale = Object.FindFirstObjectByType<EnemyAI>(FindObjectsInactive.Include); Check("Dr. Hale is not there yet", !hale.gameObject.activeInHierarchy);
            var progress = WardProgress.Instance;
            T One<T>() where T : MonoBehaviour => Object.FindFirstObjectByType<T>();
            var box = One<FuseBox>(); var board = One<XRayBoard>(); var locker = One<CodeLock>(); var gen = One<GeneratorSwitch>(); var exit = One<WardExit>();

            Check("opening instructions are shown", DialogueUI.IsOpen);
            Shot("p_intro_ui", true); while (Wait(4)) yield return true;
            CloseTalk();
            t = Time.time; while (Wait(.6f)) yield return true;
            Check("player is free after the instructions", !PlayerFreeze.Frozen);
            hands.GetComponent<ThirdPersonMovement>().enabled = false;
            t = Time.time; while (Wait(1.5f)) yield return true;
            int seen = One<WardGuide>().GetComponentsInChildren<Renderer>().Count(r => r.enabled);
            Check("footprints lead to the first fuse", seen > 6, $"{seen} prints");
            t = Time.time;
            Shot("p_guide_ui", true); while (Wait(1.6f)) yield return true;

            // Adam's story
            body.enabled = false; body.transform.position = new Vector3(-4.6f, .93f, 15); body.enabled = true;
            t = Time.time; while (Wait(3.2f)) yield return true;
            Check("Adam appears and talks", WardIntro.Playing && DialogueUI.IsOpen && One<WardIntro>().adam.GetComponentInChildren<Renderer>().enabled);
            Shot("s_adam_ui", true); while (Wait(4)) yield return true;
            CloseTalk(); t = Time.time; while (Wait(2f)) yield return true;
            Check("Adam is gone, objectives start", !WardIntro.Playing && !PlayerFreeze.Frozen && progress.KnowsStory && !One<WardIntro>().adam.GetComponentInChildren<Renderer>().enabled, progress.Objective());
            hands.GetComponent<ThirdPersonMovement>().enabled = false;

            // nothing works in the wrong order
            exit.Interact(); box.Interact(); board.Interact();
            Check("nothing opens at the start", !progress.PowerOn && !progress.Escaped && !WardUI.Instance.IsOpen, progress.Objective());
            Shot("p_dark_board", new Vector3(-6.4f, 1.7f, 56.6f), new Vector3(-6.4f, 1.5f, 58.7f));

            foreach (var fuse in Object.FindObjectsByType<FusePickup>(FindObjectsSortMode.None).OrderBy(f => f.name))
            {
                var p = fuse.transform.position; bool ok = Reach(fuse, p);
                Check("  guide line has a way to it", StoryGuide.SampleFloor(p, out var fp) && NavMesh.CalculatePath(new Vector3(0, 0, 10), fp, NavMesh.AllAreas, new NavMeshPath()));
                Shot("p_" + fuse.name, body.transform.position + Vector3.up * .7f, p);
                Check(fuse.name + " can be reached", ok, $"{p}");
                fuse.Interact(); t = Time.time; while (Wait(.2f)) yield return true;
            }
            Check("4 fuses counted", progress.FusesFound == 4, progress.Objective());

            Check("fuse box can be reached", Reach(box, box.transform.position));
            box.Interact(); t = Time.time; while (Wait(.5f)) yield return true;
            Check("power is on", progress.PowerOn, progress.Objective());
            while (Wait(5.2f)) yield return true;
            Check("Hale's entrance plays", WardIntro.Playing && hale.gameObject.activeInHierarchy && DialogueUI.IsOpen, $"Hale at {hale.transform.position}");
            Shot("s_hale_ui", true); while (Wait(6)) yield return true;
            CloseTalk(); t = Time.time; while (Wait(.5f)) yield return true;
            Check("player is free after the scene", !WardIntro.Playing && !PlayerFreeze.Frozen && !PlayerStealth.Current.IsHidden, $"Hale {Vector3.Distance(hale.transform.position, body.transform.position):0} m away, {hale.CurrentState.Name}");
            hale.gameObject.SetActive(false); hands.GetComponent<ThirdPersonMovement>().enabled = false;
            Shot("p_fusebox", new Vector3(5f, 1.6f, 44.2f), box.transform.position);

            Check("X-ray board can be reached", Reach(board, board.transform.position));
            board.Interact(); t = Time.time; while (Wait(.4f)) yield return true;
            Shot("p_xray"); Shot("p_xray_ui", true); while (Wait(.8f)) yield return true;
            Check("X-ray view is open", WardUI.Instance.IsOpen && PlayerFreeze.Frozen);
            Close(); t = Time.time; while (Wait(.4f)) yield return true;
            Check("X-ray view closes, player is free", !WardUI.Instance.IsOpen && !PlayerFreeze.Frozen);

            Check("locker 13 can be reached", Reach(locker, locker.transform.position));
            Shot("p_locker", locker.transform.position + new Vector3(.4f, .5f, 1.9f), locker.transform.position);
            locker.Interact(); foreach (int d in new[] { 1, 2, 3, 4 }) WardUI.Instance.Type(d);
            Check("wrong code is refused", !progress.HasKeycard && WardUI.Instance.IsOpen);
            foreach (int d in new[] { 2, 7 }) WardUI.Instance.Type(d);
            t = Time.time; while (Wait(.3f)) yield return true; Shot("p_keypad_ui", true); while (Wait(.8f)) yield return true;
            foreach (int d in new[] { 1, 4 }) WardUI.Instance.Type(d);
            t = Time.time; while (Wait(.4f)) yield return true;
            Check("2714 opens it and gives the keycard", progress.HasKeycard && !WardUI.Instance.IsOpen && !PlayerFreeze.Frozen, progress.Objective());
            exit.Interact(); Check("exit still needs the generator", !progress.Escaped);

            foreach (var paper in Object.FindObjectsByType<ReadablePaper>(FindObjectsSortMode.None))
            {
                Check(paper.name + " can be reached", Reach(paper, paper.transform.position));
                paper.Interact(); t = Time.time; while (Wait(.3f)) yield return true;
                Shot("p_" + paper.name + "_ui", true); while (Wait(.8f)) yield return true;
                Close(); t = Time.time; while (Wait(.3f)) yield return true;
            }

            // hiding, with Hale walking up to the locker
            hale.gameObject.SetActive(true);
            foreach (var h in Object.FindObjectsByType<HideLocker>(FindObjectsSortMode.None).OrderBy(h => h.view.position.z))
                Check(h.name + " can be reached", Reach(h, h.view.position));
            var hide = Object.FindObjectsByType<HideLocker>(FindObjectsSortMode.None).First(h => h.view.position.z > 105 && h.view.position.z < 115);
            Reach(hide, hide.view.position); hide.Interact();
            hale.Agent.Warp(new Vector3(0, 0, 102)); hale.Perception.ResetSuspicion(); hale.ChangeState(hale.InvestigateState(new Vector3(0, 0, 112)));
            t = Time.time; bool shot = false, chased = false, early = false;
            while (Wait(16)) { chased |= hale.IsChasing; if (!shot && Mathf.Abs(hale.transform.position.z - hide.view.position.z) < .5f) { shot = true; Shot("p_hiding_ui", true); } if (!early && hale.transform.position.z > 104.5f) { early = true; Shot("p_hiding_early_ui", true); } yield return true; }
            Check("Hale walks past and does not find the hidden player", shot && !chased && PlayerStealth.Current.IsHidden, hale.CurrentState.Name);
            hale.gameObject.SetActive(false); Close(); t = Time.time; while (Wait(.4f)) yield return true;
            Check("stepping out works", !PlayerStealth.Current.IsHidden && !PlayerFreeze.Frozen && body.GetComponentsInChildren<Renderer>().Any(r => r.enabled));

            // the generator calls Hale
            hale.gameObject.SetActive(true); t = Time.time; while (Wait(.2f)) yield return true;
            hale.Agent.Warp(new Vector3(0, 0, 97.5f)); hale.Perception.ResetSuspicion(); hale.ChangeState(hale.Patrol);
            Check("generator can be reached", Reach(gen, gen.transform.position));
            Shot("p_generator", body.transform.position + new Vector3(-1f, .8f, 0), gen.transform.position);
            gen.Interact(); t = Time.time; while (Wait(.4f)) yield return true;
            Check("generator noise reaches Hale", hale.IsInvestigating || hale.IsChasing, hale.CurrentState.Name);
            hale.gameObject.SetActive(false);
            gen.Interact(); gen.Interact(); t = Time.time; while (Wait(.5f)) yield return true;
            Check("generator runs", progress.GeneratorOn, progress.Objective());

            Check("exit can be reached", Reach(exit, new Vector3(0, 1.2f, 142f)));
            Shot("p_exit_ready", new Vector3(0, 1.7f, 133), new Vector3(0, 1.3f, 142));
            Check("pause menu is in the scene", Object.FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include));
            exit.Interact(); t = Time.time; while (Wait(.5f)) yield return true; CloseTalk(); t = Time.time; while (Wait(1.8f)) yield return true; Shot("p_exit_open", new Vector3(0, 1.7f, 138.5f), new Vector3(0, 1.3f, 142));
            while (Wait(8)) yield return true; Shot("p_ending_ui", true); while (Wait(9)) yield return true;
            Check("ending card is shown", progress.Escaped && Object.FindFirstObjectByType<TitleCard>());
        }

        static void CloseTalk() => typeof(DialogueUI).GetMethod("Close", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(DialogueUI.Instance, null);
        static void Close() => typeof(WardUI).GetMethod("Close", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(WardUI.Instance, new object[] { true });
    }
}
#endif
