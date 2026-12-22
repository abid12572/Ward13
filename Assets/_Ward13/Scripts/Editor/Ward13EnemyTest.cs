#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Level2;
using Ward13.Story;

namespace Ward13.EditorTools
{
    /// <summary>Plays the Ward13 scene by itself and checks the enemies. Results: CharacterWork/ward13_shots/enemytest.txt</summary>
    static class Ward13EnemyTest
    {
        const string Key = "W13_EnemyTest";
        static IEnumerator<bool> test;
        static StringBuilder log;

        [MenuItem("Ward 13/Tools/Play Test Enemies (automatic)")]
        static void Run() { SessionState.SetBool(Key, true); EditorApplication.EnterPlaymode(); }

        [InitializeOnLoadMethod]
        static void Hook() => EditorApplication.update += () =>
        {
            if (!SessionState.GetBool(Key, false) || !EditorApplication.isPlaying) return;
            if (test == null) { log = new StringBuilder(); Application.logMessageReceived += (m, st, t) => { if (t != LogType.Log) log.AppendLine($"[{t}] {m.Split('\n')[0]}"); }; test = Steps(); }
            bool more; try { more = test.MoveNext(); } catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); more = false; }
            if (more) return;
            test = null; Time.timeScale = 1; Application.runInBackground = false; SessionState.SetBool(Key, false);
            File.WriteAllText(Path.Combine(Ward13Level2Check.Dir, "enemytest.txt"), log.ToString());
            EditorApplication.ExitPlaymode();
        };

        static CharacterController body;
        static void Put(float x, float z, float angle = 0)
        {
            body.enabled = false;
            body.transform.SetPositionAndRotation(new Vector3(x, .93f, z), Quaternion.Euler(0, angle, 0));
            body.enabled = true;
        }

        static void Shot(string file, Vector3 eye, Vector3 look)
        {
            var cam = Camera.main; var p = cam.transform.position; var r = cam.transform.rotation;
            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
            Ward13Level2Check.Save(cam, 960, 540, file);
            cam.transform.SetPositionAndRotation(p, r);
        }

        static void Check(string what, bool ok, string more = "") => log.AppendLine($"{(ok ? "PASS" : "FAIL")}  {what}  {more}");

        static IEnumerator<bool> Steps()
        {
            Application.runInBackground = true;
            var intro = Object.FindFirstObjectByType<WardIntro>(); if (intro) { intro.StopAllCoroutines(); intro.enabled = false; }
            float t = Time.time;
            while (Time.time - t < 3) yield return true;
            var move = Object.FindFirstObjectByType<ThirdPersonMovement>();
            body = move.GetComponent<CharacterController>();
            var hale = Object.FindFirstObjectByType<EnemyAI>(FindObjectsInactive.Include); hale.gameObject.SetActive(true); while (Time.time - t < 4) yield return true;
            var states = new List<string>(); hale.onStateChanged.AddListener(s => states.Add(s));
            Check("player registered for the enemies", PlayerStealth.Current);
            Check("Hale stands on the NavMesh", hale.Agent.isOnNavMesh, $"height {hale.transform.position.y:0.00}");
            var path = new NavMeshPath(); int bad = 0;
            foreach (var p in hale.patrolRoute.points) { hale.Agent.CalculatePath(p.position, path); if (path.status != NavMeshPathStatus.PathComplete) { bad++; log.AppendLine("  no path to " + p.name); } }
            Check("every patrol point can be reached", bad == 0);
            int rooms = 0, reached = 0;
            foreach (var d in Object.FindObjectsByType<DoorInteractable>(FindObjectsSortMode.None).Select(d => d.doorPivot).Concat(Object.FindObjectsByType<DoubleDoorInteractable>(FindObjectsSortMode.None).Select(d => d.leftDoorPivot)))
            {
                var inside = d.position + Vector3.right * Mathf.Sign(d.position.x) * 1.6f; inside.y = 0; rooms++;
                if (NavMesh.SamplePosition(inside, out var hit, 1f, NavMesh.AllAreas) && hale.Agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete) reached++;
                else log.AppendLine($"  no path into the room at x{d.position.x:0.0} z{d.position.z:0.0}");
            }
            Check("rooms Hale can enter", reached == rooms, $"{reached}/{rooms}");
            Shot("e_hale_patrol", hale.transform.position + hale.transform.forward * 2.6f + Vector3.up * 1.5f, hale.transform.position + Vector3.up * 1.1f);

            // feet: the foot that stands on the floor must not move over the floor
            foreach (var (label, speed) in new[] { ("walking", 1.25f), ("searching", 2f), ("chasing", 3.2f) })
            {
                hale.enabled = false; hale.Agent.Warp(new Vector3(0, 0, 97)); hale.Agent.isStopped = false; hale.Agent.speed = speed; hale.Agent.SetDestination(new Vector3(0, 0, 130));
                var feet = new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot }.Select(hale.animator.GetBoneTransform).ToArray();
                var was = feet.Select(f => f.position).ToArray(); var slip = new List<float>(); float low = 9; t = Time.time;
                while (Time.time - t < 6)
                {
                    hale.animator.SetFloat("Speed", hale.Agent.velocity.magnitude, .1f, Time.deltaTime);
                    if (Time.time - t > 2) for (int i = 0; i < 2; i++)
                    {
                        low = Mathf.Min(low, feet[i].position.y);
                        if (feet[i].position.y < low + .035f && was[i].y < low + .035f && Time.deltaTime > 0) { var d = feet[i].position - was[i]; d.y = 0; slip.Add(d.magnitude / Time.deltaTime); }
                    }
                    for (int i = 0; i < 2; i++) was[i] = feet[i].position;
                    yield return true;
                }
                slip.Sort(); float middle = slip.Count > 0 ? slip[slip.Count / 2] : 9;
                Check($"Hale's feet do not slide while {label}", middle < speed * .25f, $"foot on the floor moves {middle:0.00} m/s at body speed {speed:0.00}");
            }
            hale.enabled = true; hale.Agent.Warp(new Vector3(0, 0, 97.5f)); hale.ChangeState(hale.Patrol);

            // Patient 27
            var adam = Object.FindFirstObjectByType<Patient27Glimpse>(FindObjectsInactive.Include).gameObject;
            Put(0, 20); t = Time.time; while (Time.time - t < 1) yield return true;
            Shot("e_patient27_far", new Vector3(0, 1.6f, 21), adam.transform.position + Vector3.up);
            Shot("e_patient27_near", adam.transform.position + new Vector3(.3f, 1.5f, -2.4f), adam.transform.position + Vector3.up);
            Check("Patient 27 waits in the corridor", adam.activeInHierarchy);
            Put(0, 26.5f); t = Time.time; while (Time.time - t < 2.5f) yield return true;
            Check("Patient 27 vanishes when you come close", !adam.activeInHierarchy);

            // Scares
            foreach (var s in Object.FindObjectsByType<ScareWalk>(FindObjectsSortMode.None).OrderBy(s => s.transform.position.z))
            {
                var a = s.transform.position; float side = Mathf.Sign(s.endPoint.position.z - a.z);
                hale.Agent.Warp(new Vector3(0, 0, 43.5f)); hale.Perception.ResetSuspicion();
                Put(0, a.z - s.triggerDistance + .5f); t = Time.time;
                while (Time.time - t < 2.2f) yield return true;
                Shot("e_" + s.name, s.transform.position + new Vector3(.9f, 1.3f, -2.9f), s.transform.position + Vector3.up * .7f);
                Shot("e_" + s.name + "_side", s.transform.position + new Vector3(1.9f, 1.3f, .3f), s.transform.position + new Vector3(0, .8f, .3f * side));
                Shot("e_" + s.name + "_player", new Vector3(-.9f, 1.6f, a.z - s.triggerDistance + 1.5f), s.transform.position + Vector3.up * .6f);
                while (Time.time - t < 20 && s.gameObject.activeSelf) yield return true;
                Check(s.name + " plays and disappears", s.Started && !s.gameObject.activeSelf, $"after {Time.time - t:0.0} s, lamps on again: {Object.FindObjectsByType<FlickerLight>(FindObjectsSortMode.None).All(l => l.enabled)}");
            }

            // Hale sees, chases, catches; player goes back to the checkpoint
            var checkpoints = Object.FindFirstObjectByType<CheckpointRespawn>();
            Put(0, 91); t = Time.time; while (Time.time - t < .3f) yield return true;
            var expected = checkpoints.Current;
            Check("game is not frozen", !PlayerFreeze.Frozen);
            log.AppendLine($"  before the catch test: frozen {PlayerFreeze.Frozen}, dialogue {DialogueUI.IsOpen}, paused {PauseMenu.IsPaused}, screen {WardUI.Instance.IsOpen}, Hale {hale.CurrentState.Name} at z {hale.transform.position.z:0.0}, all states: {string.Join(" > ", states)}");
            hale.Agent.Warp(new Vector3(0, 0, 97.5f)); hale.PatrolIndex = 10; hale.ChangeState(hale.Patrol); states.Clear();
            var health = PlayerHealth.Instance; var when = new List<string>(); int hits = 0; bool dead = false; float hitAt = 0; float shotAt = -1;
            System.Action<EnemyAI> died = e => dead = true; PlayerHealth.Died += died;
            Put(0, 107); hale.transform.rotation = Quaternion.identity; t = Time.time; bool pic = false; move.enabled = false;
            while (Time.time - t < 30 && !dead)
            {
                if (!pic && hale.IsChasing && Vector3.Distance(hale.transform.position, body.transform.position) < 4) { pic = true; Shot("e_hale_chase", body.transform.position + Vector3.up * .8f, hale.transform.position + Vector3.up * 1.1f); }
                if (health.Hits > hits) { hits = health.Hits; when.Add($"{Time.time - t:0.0}"); if (hits == 1) { hitAt = Time.time; Shot("e_hale_hit", body.transform.position + new Vector3(2.1f, .6f, .3f), (hale.transform.position + body.transform.position) / 2 + Vector3.up * .4f); shotAt = Time.time + .35f; } }
                if (shotAt > 0 && Time.time > shotAt) { shotAt = -1; ScreenCapture.CaptureScreenshot(Path.Combine(Ward13Level2Check.Dir, $"e_blood_{hits}_ui.png")); if (hits == 1) { } }
                if (hits == 2 && when.Count == 2 && shotAt < 0 && !System.IO.File.Exists(Path.Combine(Ward13Level2Check.Dir, "e_blood_2_ui.png"))) shotAt = Time.time + .35f;
                yield return true;
            }
            PlayerHealth.Died -= died;
            if (health.Hits > hits) when.Add($"{Time.time - t:0.0}");
            Check("Hale sees the player and chases him", states.Contains("Chase"), string.Join(" > ", states));
            Check("three hits, with time to run in between", dead && when.Count == 3, "hits at " + string.Join(", ", when) + " s");
            float r = Time.realtimeSinceStartup; bool fallen = false;
            while (Time.realtimeSinceStartup - r < 8) { if (!fallen && Time.realtimeSinceStartup - r > 1.5f) { fallen = true; ScreenCapture.CaptureScreenshot(Path.Combine(Ward13Level2Check.Dir, "e_death_ui.png")); } yield return true; }
            Check("player is back at the last checkpoint with full health", Mathf.Abs(body.transform.position.z - expected.position.z) < 1f && health.Hits == 0, $"{expected.name}, z {body.transform.position.z:0.0}");
            Check("player can move again, time is normal, screen is clear", move.enabled && !PlayerFreeze.Frozen && Time.timeScale == 1 && Ward13.Horror.ScreenFader.Instance.Alpha < .01f);
            Check("Hale was sent far away and is active", hale.enabled && Vector3.Distance(hale.transform.position, body.transform.position) > 20, $"{Vector3.Distance(hale.transform.position, body.transform.position):0} m, {hale.CurrentState.Name}");

            // One hit, then run and hide in a locker
            hale.Agent.Warp(new Vector3(0, 0, 100)); hale.PatrolIndex = 10; hale.ChangeState(hale.Patrol); hale.transform.rotation = Quaternion.identity; move.enabled = false;
            Put(0, 103); t = Time.time; while (Time.time - t < 12 && health.Hits == 0) yield return true;
            Check("he hits once", health.Hits == 1);
            t = Time.time;
            while (Mathf.Abs(body.transform.position.z - 111f) > .3f && Time.time - t < 5) { body.Move((Vector3.forward * 3.9f + Vector3.down * 3) * Time.deltaTime); yield return true; }
            var locker = Object.FindObjectsByType<HideLocker>(FindObjectsSortMode.None).First(h => Mathf.Abs(h.view.position.z - 111f) < 1f);
            locker.Interact(); bool hid = PlayerStealth.Current.IsHidden; t = Time.time;
            while (Time.time - t < 12) yield return true;
            Check("after a hit there is time to run and hide", hid && health.Hits <= 1 && PlayerStealth.Current.IsHidden, $"Hale: {hale.CurrentState.Name}, hits {health.Hits}");
            typeof(WardUI).GetMethod("Close", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(WardUI.Instance, new object[] { true });
            t = Time.time; while (Time.time - t < .3f) yield return true;
            health.HealFully();

            // Escape by running
            hale.Agent.Warp(new Vector3(0, 0, 66)); hale.Perception.ResetSuspicion(); hale.PatrolIndex = 4; hale.ChangeState(hale.Patrol); hale.transform.rotation = Quaternion.identity; states.Clear();
            Put(0, 72.5f); move.enabled = false; t = Time.time;
            while (Time.time - t < 8 && !hale.IsChasing) yield return true;
            float started = Vector3.Distance(hale.transform.position, body.transform.position);
            foreach (var goal in new[] { new Vector3(0, 0, 84.8f), new Vector3(0, 0, 96), new Vector3(0, 0, 112), new Vector3(0, 0, 140) })
                while (!PlayerFreeze.Frozen && Mathf.Abs(body.transform.position.z - goal.z) > .3f)
                { var d = goal - body.transform.position; d.y = 0; body.transform.rotation = Quaternion.LookRotation(d); body.Move((d.normalized * 3.9f + Vector3.down * 3) * Time.deltaTime); yield return true; }
            Check("running gets you away", !PlayerFreeze.Frozen, $"gap {started:0.0} m -> {Vector3.Distance(hale.transform.position, body.transform.position):0.0} m");
            move.enabled = true;

            // He loses you and goes back to patrol; opens doors on the way
            Put(-8, 26); t = Time.time; Time.timeScale = 4;
            while (Time.time - t < 60 && !states.Contains("Return") ) yield return true;
            Check("Hale searches, gives up and returns", states.Contains("Search") && states.Contains("Return"), string.Join(" > ", states));
            var visited = new HashSet<int>(); t = Time.time; float stuck = 0; Vector3 last = hale.transform.position;
            while (Time.time - t < 320 && visited.Count < hale.patrolRoute.Count)
            {
                for (int i = 0; i < hale.patrolRoute.Count; i++) if (Vector3.Distance(hale.patrolRoute.GetPoint(i), hale.transform.position) < .8f) visited.Add(i);
                if ((hale.transform.position - last).sqrMagnitude > .01f) { last = hale.transform.position; stuck = Time.time; }
                else if (stuck > 0 && Time.time - stuck > 8) { log.AppendLine($"  Hale stands still at {hale.transform.position} state {hale.CurrentState.Name}"); stuck = Time.time; }
                yield return true;
            }
            Check("Hale walks his whole patrol route", visited.Count == hale.patrolRoute.Count, $"{visited.Count}/{hale.patrolRoute.Count} points in {Time.time - t:0} s");
            var surgery = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).First(d => d.name == "Door_SURGERY").GetComponentInChildren<DoubleDoorInteractable>();
            Check("Hale opened the surgery door himself", Mathf.Abs(Mathf.DeltaAngle(0, surgery.leftDoorPivot.localEulerAngles.y)) > 30);
        }
    }
}
#endif
