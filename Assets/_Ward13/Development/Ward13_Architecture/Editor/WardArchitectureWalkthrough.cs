using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UObject = UnityEngine.Object;

namespace Ward13.EditorTools
{
    [InitializeOnLoad]
    public static class WardArchitectureWalkthrough
    {
        private const string Key = "Ward13.Architecture.Walkthrough.";
        private const string Production = "Assets/_Ward13/Scenes/VerticalSlice/Ward13.unity";
        private static readonly string[] Characters = { "Abid", "Areeba", "Haider" };
        private static CharacterController player;
        private static Camera camera;
        private static ThirdPersonCamera orbit;
        private static Transform left, right;
        private static Keyboard keyboard;
        private static Mouse mouse;
        private static ProfilerRecorder batches, setPass, triangles;
        private static readonly List<float> FrameTimes = new();
        private static readonly List<long[]> Rendering = new();
        private static readonly List<string> Outcomes = new();
        private static readonly Queue<Step> Steps = new();
        private static Step step;
        private static float started, runStarted, minimumArm, landingMinimumArm, landingMaximumArm;
        private static int frame, groundedFrames, observedFrames, severelyCompressedFrames;
        private static int cameraCentersInSolids, cameraOutside, landingFrames, landingCentersInSolids, landingOutside;
        private static bool automation;
        private static bool blockedClosedExit, leafCollision;
        private static string character, output;
        private static bool inputOwned;
        private static CursorLockMode previousCursor;
        private static bool previousCursorVisible;
        private static readonly Vector3 LeftClosed = new(-.58f, 1.29f, 142.2f);
        private static readonly Vector3 RightClosed = new(.58f, 1.29f, 142.2f);
        private static readonly Vector3 LeftOpen = new(-1.73f, 1.29f, 142.2f);
        private static readonly Vector3 RightOpen = new(1.73f, 1.29f, 142.2f);

        private sealed class Step
        {
            public string Label;
            public Vector2? Point;
            public float Pause;
            public float? Yaw;
            public Action Enter;
            public Action Exit;
            public bool Sprint;
        }

        static WardArchitectureWalkthrough()
        {
            EditorApplication.playModeStateChanged += Changed;
        }

        [MenuItem("Ward13/Architecture/Live validation/Walk as Abid")]
        private static void Abid() => Launch("Abid", "");
        [MenuItem("Ward13/Architecture/Live validation/Walk as Areeba")]
        private static void Areeba() => Launch("Areeba", "");
        [MenuItem("Ward13/Architecture/Live validation/Walk as Haider")]
        private static void Haider() => Launch("Haider", "");
        [MenuItem("Ward13/Architecture/Live validation/Open sliding exit")]
        private static void OpenDoor() => ManualDoor(true);
        [MenuItem("Ward13/Architecture/Live validation/Close sliding exit")]
        private static void CloseDoor() => ManualDoor(false);

        private static void ManualDoor(bool open)
        {
            if (!EditorApplication.isPlaying || !player || automation ||
                SceneManager.GetActiveScene().path != WardArchitecture.ScenePath) return;
            if (!open && player.transform.position.z > 141.5f && player.transform.position.z < 142.9f)
            {
                Debug.Log("Move clear of the threshold before closing the test leaves.");
                return;
            }
            SetDoor(open ? 1 : 0);
        }

        public static string Launch(string chosen, string reportDirectory)
        {
            var s = SceneManager.GetActiveScene();
            if (EditorApplication.isPlayingOrWillChangePlaymode || s.isDirty ||
                s.path != WardArchitecture.ScenePath || SceneManager.sceneCount != 1 ||
                !Characters.Contains(chosen))
                throw new InvalidOperationException("Open the saved isolated architecture scene alone in Edit Mode.");
            if (reportDirectory.Length > 0 && !Directory.Exists(reportDirectory))
                throw new DirectoryNotFoundException(reportDirectory);
            var reference = EditorSceneManager.OpenPreviewScene(Production);
            try
            {
                var controller = reference.GetRootGameObjects()
                    .SelectMany(o => o.GetComponentsInChildren<ThirdPersonCamera>(true)).Single();
                SessionState.SetString(Key + "Camera", EditorJsonUtility.ToJson(controller));
                var lens = controller.GetComponent<Camera>();
                SessionState.SetFloat(Key + "Fov", lens.fieldOfView);
                SessionState.SetFloat(Key + "Near", lens.nearClipPlane);
                SessionState.SetFloat(Key + "Far", lens.farClipPlane);
            }
            finally { EditorSceneManager.ClosePreviewScene(reference); }
            SessionState.SetString(Key + "Character", chosen);
            SessionState.SetString(Key + "Output", reportDirectory);
            previousCursor = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            SessionState.SetInt(Key + "Cursor", (int)previousCursor);
            SessionState.SetBool(Key + "CursorVisible", previousCursorVisible);
            EditorApplication.isPlaying = true;
            return "Armed isolated walkthrough for " + chosen;
        }

        private static void Changed(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetString(Key + "Character", "") != "")
            {
                try { StartWalkthrough(); }
                catch (Exception error)
                {
                    Debug.LogException(error);
                    EditorApplication.isPlaying = false;
                }
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                EditorApplication.update -= Tick;
                if (inputOwned)
                {
                    if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
                    if (mouse != null && mouse.added) InputSystem.RemoveDevice(mouse);
                }
                inputOwned = false;
                batches.Dispose();
                setPass.Dispose();
                triangles.Dispose();
                Steps.Clear();
                step = null;
            }
            else if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetString(Key + "Character", "") != "")
            {
                Cursor.lockState = (CursorLockMode)SessionState.GetInt(Key + "Cursor", 0);
                Cursor.visible = SessionState.GetBool(Key + "CursorVisible", true);
                SessionState.EraseString(Key + "Character");
                SessionState.EraseString(Key + "Camera");
                SessionState.EraseString(Key + "Output");
            }
        }

        private static void StartWalkthrough()
        {
            if (SceneManager.GetActiveScene().path != WardArchitecture.ScenePath)
                throw new InvalidOperationException("Walkthrough did not enter the isolated architecture scene.");
            character = SessionState.GetString(Key + "Character", "");
            output = SessionState.GetString(Key + "Output", "");
            automation = output.Length > 0;
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Ward13/Prefabs/VerticalSlice/" + character + "Placeholder.prefab");
            var prefab = UObject.Instantiate(original, new Vector3(0, 1.10f, -.65f), Quaternion.identity);
            prefab.name = character + " [live validation]";
            player = prefab.GetComponent<CharacterController>();
            var rig = new GameObject("Temporary production camera validation");
            rig.tag = "MainCamera";
            rig.transform.position = new Vector3(0, 1.7f, -1.8f);
            camera = rig.AddComponent<Camera>();
            camera.fieldOfView = SessionState.GetFloat(Key + "Fov", 60);
            camera.nearClipPlane = SessionState.GetFloat(Key + "Near", .07f);
            camera.farClipPlane = SessionState.GetFloat(Key + "Far", 1000f);
            rig.AddComponent<AudioListener>();
            orbit = rig.AddComponent<ThirdPersonCamera>();
            EditorJsonUtility.FromJsonOverwrite(SessionState.GetString(Key + "Camera", ""), orbit);
            orbit.target = prefab.transform.Find("CameraTarget");
            prefab.GetComponent<ThirdPersonMovement>().cameraTransform = rig.transform;
            prefab.GetComponent<PlayerInteraction>().playerCamera = camera;
            left = GameObject.Find("L sliding leaf").transform;
            right = GameObject.Find("R sliding leaf").transform;
            SetDoor(1);
            var gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
            EditorWindow.GetWindow(gameView).Focus();
            if (!automation) return;

            keyboard = InputSystem.AddDevice<Keyboard>("Ward13WalkthroughKeyboard");
            mouse = InputSystem.AddDevice<Mouse>("Ward13WalkthroughMouse");
            inputOwned = true;
            batches = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count");
            setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count");
            triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
            FrameTimes.Clear(); Rendering.Clear(); Outcomes.Clear(); Steps.Clear();
            minimumArm=landingMinimumArm=99; landingMaximumArm=0;
            groundedFrames=observedFrames=severelyCompressedFrames=0;
            cameraCentersInSolids=cameraOutside=landingFrames=landingCentersInSolids=landingOutside=0;
            blockedClosedExit=leafCollision=false;
            BuildRoute();
            runStarted=Time.unscaledTime;
            frame=-1;
            EditorApplication.update += Tick;
        }

        private static void Go(string label, float x, float z, bool sprint=false) =>
            Steps.Enqueue(new Step {Label=label,Point=new Vector2(x,z),Sprint=sprint});
        private static void Hold(string label, float seconds, Action enter=null, Action exit=null, float? yaw=null) =>
            Steps.Enqueue(new Step {Label=label,Pause=seconds,Enter=enter,Exit=exit,Yaw=yaw});

        private static void RoomDoors(float min, float max)
        {
            string[] rows=File.ReadAllLines(Path.GetFullPath("../Ward13_Production_Specification/Ward13_Opening_Manifest.csv"));
            foreach(var columns in rows.Skip(1).Where(r=>r.Contains(",primary door,")).Select(r=>r.Split(',')))
            {
                float z=float.Parse(columns[11],System.Globalization.CultureInfo.InvariantCulture);
                if (z<min || z>=max) continue;
                float x=float.Parse(columns[9],System.Globalization.CultureInfo.InvariantCulture)>0?3.45f:-3.45f;
                Go(columns[0]+" approach",0,z);
                Go(columns[0]+" through",x,z);
                Go(columns[0]+" return",0,z);
            }
        }

        private static void BuildRoute()
        {
            Hold("grounded spawn",.6f);
            Go("W01 arrival",0,3);
            Go("C01 and W02 entry",0,13,true);
            if(character=="Abid") RoomDoors(12,28);
            else
            {
                Go("isolation window approach",0,21);
                Go("isolation doorway",3.4f,21);
                Go("isolation return",0,21);
            }
            Go("patient observation corridor",0,25);
            Hold("patient observation look",.3f,yaw:270);
            Go("C02 and W03 entry",0,35,true);
            if(character=="Abid") RoomDoors(34,46);
            Go("C03 and W04 entry",0,53,true);
            if(character=="Abid") RoomDoors(52,68);
            Go("observation crossing approach",0,56.5f);
            Go("Experiment Room",7,56.5f);
            Go("experiment observation approach",6.8f,59.2f);
            Hold("experiment glazing look",.3f,yaw:320);
            Go("experiment lane",7,60.0f);
            Go("B01 window and connector",7,73,true);
            Go("B01 Fire-Damaged Ward",7,78);
            Go("B01 south rejoin",0,78);
            if(character!="Haider")
            {
                Go("B01 re-enter Fire-Damaged Ward",7,78);
                Go("B01 Z82 extension",7,85);
                Go("B01 north widened rejoin",0,85);
                Go("return to B02 entry",0,78);
            }
            Go("W05 Burned Patient Room", -7,78);
            Go("B02 collapsed utility and C05 bypass", -7,92,true);
            Go("B02 Administration Office", -7,97.5f);
            Go("B02 widened return",0,97.5f);
            if(character=="Abid")
            {
                Go("C05 north approach",0,89,true);
                Go("C05 south approach",0,87);
                RoomDoors(74,88);
                Go("C04 north approach",0,74.7f);
                Go("C04 south approach",0,67,true);
                Go("C04 and W05 main corridor",0,75,true);
                Go("C05 and W06 main corridor",0,95,true);
                RoomDoors(94,108);
            }
            Go("C06 and W07 entry",0,115,true);
            if(character=="Abid") RoomDoors(114,128);
            Go("generator door approach",0,118.5f);
            Go("generator service aisle",5.5f,118.5f);
            Go("generator walk along foundation",5.5f,119.8f);
            Go("generator turn",5.5f,118.5f);
            Go("generator room return",0,118.5f);
            Go("C07 and W08 escape corridor",0,135,true);
            Go("vestibule",0,141.2f);
            Hold("closed leaves settle before walking",.25f,()=>SetDoor(0),null,0);
            Hold("closed exit blocks walking",.85f,null,null,0);
            Hold("sliding exit motion",1.15f);
            Go("protected landing",0,143.05f);
            Hold("landing camera forward",.42f,yaw:0);
            Hold("landing camera right",.42f,yaw:90);
            Hold("landing camera rear",.42f,yaw:180);
            Hold("landing camera left",.42f,yaw:270);
            Go("landing turn across",.85f,143.05f);
            Go("landing return to vestibule",.4f,140.9f);
            Go("camera recovery in escape corridor",0,136.5f);
            Hold("recovery hold",.4f,yaw:0);
        }

        private static void SetDoor(float t)
        {
            left.position=Vector3.Lerp(LeftClosed,LeftOpen,t);
            right.position=Vector3.Lerp(RightClosed,RightOpen,t);
            Physics.SyncTransforms();
        }

        private static void Inputs(float? desiredYaw, params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            if(!desiredYaw.HasValue) return;
            float current=Quaternion.LookRotation(orbit.AimHeading).eulerAngles.y;
            float delta=Mathf.DeltaAngle(current,desiredYaw.Value);
            if (Mathf.Abs(delta)>.8f)
            {
                mouse.MakeCurrent();
                InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(delta/orbit.mouseSensitivity,0));
            }
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || !player || !automation) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount==frame) return;
            frame=Time.frameCount;
            if (Time.unscaledTime-runStarted>210f){Finish("run timeout");return;}
            Sample();
            if(step==null)
            {
                if(Steps.Count==0){Finish("route completed");return;}
                step=Steps.Dequeue();
                started=Time.unscaledTime;
                step.Enter?.Invoke();
            }
            float age=Time.unscaledTime-started;
            Vector3 p=player.transform.position;
            if(step.Point.HasValue)
            {
                var delta=step.Point.Value-new Vector2(p.x,p.z);
                if(delta.magnitude<.16f)
                {
                    Done(player.isGrounded,"checkpoint "+p.ToString("F2"));
                    return;
                }
                if(age>Mathf.Max(10,delta.magnitude*.6f+10))
                {
                    Done(false,"blocked or timeout near "+p.ToString("F2"));
                    Finish("route interrupted");
                    return;
                }
                float yaw=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
                float aim=Quaternion.LookRotation(orbit.AimHeading).eulerAngles.y;
                bool turn=Mathf.Abs(Mathf.DeltaAngle(aim,yaw))>8;
                Inputs(yaw,turn ? Array.Empty<Key>() : step.Sprint && delta.magnitude>.8f ?
                    new[]{UnityEngine.InputSystem.Key.W,UnityEngine.InputSystem.Key.LeftShift} :
                    new[]{UnityEngine.InputSystem.Key.W});
                return;
            }

            if(step.Label=="closed exit blocks walking")
                Inputs(0,UnityEngine.InputSystem.Key.W);
            else
                Inputs(step.Yaw);
            if(step.Label=="sliding exit motion")
            {
                SetDoor(Mathf.Clamp01(age/.95f));
                foreach(var t in new[]{left,right})
                {
                    var box=t.GetComponentInChildren<BoxCollider>().bounds;
                    leafCollision |= Physics.OverlapBox(box.center,box.extents-Vector3.one*.003f,Quaternion.identity,
                        ~0,QueryTriggerInteraction.Ignore).Any(c=>!c.transform.IsChildOf(t));
                }
            }
            if(age<step.Pause)return;
            if(step.Label=="closed exit blocks walking")blockedClosedExit=p.z<142.08f && p.z>141.25f;
            bool success=step.Label=="closed exit blocks walking"?blockedClosedExit:
                step.Label=="sliding exit motion"?!leafCollision:true;
            Done(success, "at "+p.ToString("F2"));
        }

        private static void Done(bool pass,string note)
        {
            Inputs(null);
            Outcomes.Add((pass?"PASS ":"FAIL ")+step.Label+" "+note);
            step.Exit?.Invoke();
            step=null;
        }

        private static void Sample()
        {
            if(Time.unscaledTime-runStarted>3)
            {
                FrameTimes.Add(Time.unscaledDeltaTime*1000);
                if(frame%12==0 && batches.Valid && setPass.Valid && triangles.Valid &&
                    batches.LastValue>0 && triangles.LastValue>0)
                    Rendering.Add(new[]{batches.LastValue,setPass.LastValue,triangles.LastValue});
            }
            observedFrames++;
            if(player.isGrounded)groundedFrames++;
            if(!orbit.target)return;
            float arm=Vector3.Distance(camera.transform.position,orbit.target.position);
            minimumArm=Mathf.Min(minimumArm,arm);
            if(arm<.55f)severelyCompressedFrames++;
            int mask=Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player");
            bool inSolid=Physics.CheckSphere(camera.transform.position,.045f,mask,QueryTriggerInteraction.Ignore);
            // Above the floor and below the smallest occupied ceiling, a clear vertical
            // segment is inside when the capsule sees an overhead architectural collider.
            bool outside=!Physics.Raycast(camera.transform.position,Vector3.up,2.5f,mask,QueryTriggerInteraction.Ignore);
            if(inSolid)cameraCentersInSolids++;
            if(outside)cameraOutside++;
            if(player.transform.position.z>142.61f)
            {
                landingFrames++;
                landingMinimumArm=Mathf.Min(landingMinimumArm,arm);
                landingMaximumArm=Mathf.Max(landingMaximumArm,arm);
                if(inSolid)landingCentersInSolids++;
                if(outside)landingOutside++;
            }
        }

        private static float Percentile(IEnumerable<float> source,float fraction)
        {
            var sorted=source.OrderBy(x=>x).ToArray();
            return sorted.Length==0?0:sorted[Mathf.Clamp(Mathf.CeilToInt(sorted.Length*fraction)-1,0,sorted.Length-1)];
        }

        private static void Finish(string reason)
        {
            EditorApplication.update-=Tick;
            Inputs(null);
            var data=new List<string>
            {
                character+" "+reason,
                "Input: production movement and camera, virtual keyboard and mouse, one initial spawn only.",
                $"Grounded frames {groundedFrames}/{observedFrames}.",
                $"Camera minimum arm {minimumArm:F3} m; <0.55 m frames {severelyCompressedFrames}; camera center overlap frames {cameraCentersInSolids}; no-ceiling probe frames {cameraOutside}.",
                $"Landing frames {landingFrames}; arm range {landingMinimumArm:F3}..{landingMaximumArm:F3} m; camera center overlap frames {landingCentersInSolids}; no-ceiling probe frames {landingOutside}.",
                $"Editor Play Mode frame samples {FrameTimes.Count}; median {Percentile(FrameTimes,.5f):F2} ms; p95 {Percentile(FrameTimes,.95f):F2} ms.",
                $"Render samples {Rendering.Count}; medians batches/SetPass/triangles {Percentile(Rendering.Select(x=>(float)x[0]),.5f):F0}/{Percentile(Rendering.Select(x=>(float)x[1]),.5f):F0}/{Percentile(Rendering.Select(x=>(float)x[2]),.5f):F0}."
            };
            data.AddRange(Outcomes);
            File.WriteAllLines(Path.Combine(output,character+".txt"),data);
            EditorApplication.isPlaying=false;
        }
    }
}
