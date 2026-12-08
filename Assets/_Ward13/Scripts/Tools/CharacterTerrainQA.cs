using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only edge-case QA: drives each character over the stairs and the ramp (up and down, walk / run / crouch),
    /// stands them across a step edge and sideways on the slope, and runs a walk-run-stop-crouch-turn sequence on flat
    /// ground. Measures how far each foot sinks into or floats above the real surface, whether the character got stuck,
    /// and any hip "pops" between frames. Renders a side-view strip per scenario.
    /// Output: CharacterWork/_QA/Terrain_&lt;run&gt;/ (outside Assets). Started from Ward 13 > Tools (Play mode).
    /// </summary>
    public class CharacterTerrainQA : MonoBehaviour
    {
        public CharacterTestRig rig;
        public string outputFolder;
        public int cell = 256;
        public bool running;

        const int Shots = 6;

        enum Kind { Drive, Stand, Sequence }

        struct Scenario
        {
            public string name; public Kind kind;
            public Vector3 start; public Vector3 dir; public bool run, crouch;
            public float maxTime; public float goalAlong;   // Drive: done when position·dir passes goalAlong
        }

        // Scene layout (Ward13CharacterTestScene): steps 15 cm x 6 at x=-6, z 5.7..9.3, top platform to z 12.3;
        // 13 degree ramp at x=6 from z~5 up to the platform at z 12.9..15.9 (top 1.8 m).
        static readonly Scenario[] Scenarios =
        {
            new Scenario { name = "Stairs up (walk)",   kind = Kind.Drive, start = new Vector3(-6f, 0f, 3.5f),  dir = Vector3.forward, maxTime = 7f, goalAlong = 11.5f },
            new Scenario { name = "Stairs down (walk)", kind = Kind.Drive, start = new Vector3(-6f, 0.9f, 11.8f), dir = Vector3.back, maxTime = 7f, goalAlong = -3.8f },
            new Scenario { name = "Stairs up (run)",    kind = Kind.Drive, start = new Vector3(-6f, 0f, 2.5f),  dir = Vector3.forward, run = true, maxTime = 5f, goalAlong = 11.5f },
            new Scenario { name = "Stairs up (crouch)", kind = Kind.Drive, start = new Vector3(-6f, 0f, 4.2f),  dir = Vector3.forward, crouch = true, maxTime = 10f, goalAlong = 11.0f },
            new Scenario { name = "Ramp up (walk)",     kind = Kind.Drive, start = new Vector3(6f, 0f, 3.0f),   dir = Vector3.forward, maxTime = 9f, goalAlong = 13.8f },
            new Scenario { name = "Ramp down (run)",    kind = Kind.Drive, start = new Vector3(6f, 1.8f, 14.8f), dir = Vector3.back, run = true, maxTime = 6f, goalAlong = -3.5f },
            new Scenario { name = "Step edge (idle)",   kind = Kind.Stand, start = new Vector3(-6f, 0.45f, 7.5f), dir = Vector3.right, maxTime = 2.5f },
            new Scenario { name = "Slope side (idle)",  kind = Kind.Stand, start = new Vector3(6f, 1.0f, 9f),   dir = Vector3.right, maxTime = 2.5f },
            new Scenario { name = "Walk-run-stop-crouch-turn", kind = Kind.Sequence, start = new Vector3(14f, 0f, -6f), dir = Vector3.left, maxTime = 9f },
        };

        public IEnumerator Run(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;
            Directory.CreateDirectory(outputFolder);
            var report = new StringBuilder();
            report.AppendLine("character,scenario,reachedGoal,sinkMaxCm,plantedFloatMedianCm,plantedFloatP90Cm,framesSunk3cm,frames,maxHipPopCm,ankleRestL_cm,ankleRestR_cm");

            var camGo = new GameObject("QA_TerrainCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 40f; cam.nearClipPlane = 0.05f; cam.enabled = false;
            var rt = new RenderTexture(cell, cell, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var readTex = new Texture2D(cell, cell, TextureFormat.RGB24, false);

            var allRenderers = chars.ToDictionary(c => c, c => c.GetComponentsInChildren<Renderer>());
            var controlledBefore = chars.Where(c => c.IsControlled).ToList();
            bool rigWas = rig != null && rig.enabled;
            if (rig != null) rig.enabled = false;   // stop the player input from overriding our Drive()
            var wanderBefore = chars.ToDictionary(c => c, c => c.wander);
            foreach (var c in chars) { c.wander = false; c.SetControlled(false); }

            foreach (var c in chars)
            {
                foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = kv.Key == c;
                Vector3 savedPos = c.transform.position; Quaternion savedRot = c.transform.rotation;
                Animator anim = c.GetComponentInChildren<Animator>();
                Transform lf = anim.GetBoneTransform(HumanBodyBones.LeftFoot), rf = anim.GetBoneTransform(HumanBodyBones.RightFoot);
                Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);
                c.SetControlled(true);

                // Baseline: ankle height above flat ground while standing idle (what "planted" looks like for this body).
                Teleport(c, savedPos, c.transform.forward);
                c.Drive(Vector3.zero, false);
                if (c.Crouching) c.ToggleCrouch();
                yield return new WaitForSeconds(1.5f);
                float restL = 9f, restR = 9f;
                for (int i = 0; i < 20; i++)
                {
                    yield return new WaitForEndOfFrame();
                    restL = Mathf.Min(restL, lf.position.y - GroundY(lf.position));
                    restR = Mathf.Min(restR, rf.position.y - GroundY(rf.position));
                }

                var sheet = new Texture2D(cell * Shots, cell * Scenarios.Length, TextureFormat.RGB24, false);
                for (int s = 0; s < Scenarios.Length; s++)
                {
                    Scenario sc = Scenarios[s];
                    if (c.Crouching != sc.crouch) c.ToggleCrouch();
                    c.Drive(Vector3.zero, false);
                    Teleport(c, sc.start + Vector3.up * 0.15f, sc.dir);
                    yield return new WaitForSeconds(1.0f);   // land and settle (IK body offset is smoothed)

                    var gaps = new List<float>(); var planted = new List<float>();
                    float sinkMax = 0f, maxPop = 0f; int sunk = 0, frames = 0;
                    Vector3 prevL = lf.position, prevR = rf.position; float prevHipsRel = float.NaN;
                    float t0 = Time.time; int shot = 0; bool reached = sc.kind != Kind.Drive;
                    int row = Scenarios.Length - 1 - s;

                    while (Time.time - t0 < sc.maxTime)
                    {
                        float t = Time.time - t0;
                        if (sc.kind == Kind.Drive) c.Drive(sc.dir, sc.run);
                        else if (sc.kind == Kind.Sequence) SequenceInput(c, sc.dir, t);

                        yield return new WaitForEndOfFrame();
                        float dt = Mathf.Max(Time.deltaTime, 1e-4f);
                        frames++;
                        Measure(lf, restL, ref prevL, dt, gaps, planted, ref sinkMax, ref sunk);
                        Measure(rf, restR, ref prevR, dt, gaps, planted, ref sinkMax, ref sunk);
                        float hipsRel = hips.position.y - c.transform.position.y;
                        if (!float.IsNaN(prevHipsRel)) maxPop = Mathf.Max(maxPop, Mathf.Abs(hipsRel - prevHipsRel));
                        prevHipsRel = hipsRel;

                        if (shot < Shots && t >= sc.maxTime * shot / Shots * (sc.kind == Kind.Drive ? 0.8f : 1f))
                        {
                            Shoot(cam, rt, readTex, sheet, c.transform, shot, row);
                            shot++;
                        }
                        if (sc.kind == Kind.Drive && Vector3.Dot(c.transform.position, sc.dir) >= sc.goalAlong) { reached = true; break; }
                    }
                    while (shot < Shots) { Shoot(cam, rt, readTex, sheet, c.transform, shot, row); shot++; }
                    c.Drive(Vector3.zero, false);

                    planted.Sort();
                    float med = planted.Count > 0 ? planted[planted.Count / 2] : 0f;
                    float p90 = planted.Count > 0 ? planted[Mathf.Min(planted.Count - 1, (int)(planted.Count * 0.9f))] : 0f;
                    report.AppendLine(string.Join(",", c.name, sc.name, reached ? "yes" : "NO",
                        (sinkMax * 100f).ToString("0.0"), (med * 100f).ToString("0.0"), (p90 * 100f).ToString("0.0"),
                        sunk, frames, (maxPop * 100f).ToString("0.0"), (restL * 100f).ToString("0.0"), (restR * 100f).ToString("0.0")));
                }

                if (c.Crouching) c.ToggleCrouch();
                c.SetControlled(false);
                Teleport(c, savedPos, savedRot * Vector3.forward);
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(outputFolder, c.name + ".jpg"), sheet.EncodeToJPG(88));
                Destroy(sheet);
            }

            foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = true;
            foreach (var c in chars) { c.wander = wanderBefore[c]; c.SetControlled(controlledBefore.Contains(c)); }
            if (rig != null) rig.enabled = rigWas;
            File.WriteAllText(Path.Combine(outputFolder, "terrain_metrics.csv"), report.ToString());
            File.WriteAllText(Path.Combine(outputFolder, "README.txt"),
                "Each <character>.jpg: rows top->bottom = " + string.Join(", ", Scenarios.Select(x => x.name)) + "; 6 side-view frames per row.\n" +
                "terrain_metrics.csv (cm): sinkMax = deepest a foot went INTO the surface (vs its idle ankle height);\n" +
                "plantedFloat = how far a planted (slow) foot hovers above the surface (median / 90th percentile);\n" +
                "framesSunk3cm = foot-frames more than 3 cm into the surface; maxHipPop = largest hip jump between frames;\n" +
                "reachedGoal = the character made it to the top/bottom (NO = got stuck).\n");
            Destroy(camGo); rt.Release();
            running = false;
            Debug.Log("[Ward 13] Terrain QA finished: " + outputFolder);
        }

        /// <summary>
        /// Film strip of the character really moving (walk, run) seen from the player camera (behind) and the side,
        /// 12 frames at 24 fps, with the foot grounder ON and OFF, so foot / body problems that only show while moving
        /// can be seen and compared. One image per character: Filmstrip_&lt;name&gt;.jpg.
        /// </summary>
        public IEnumerator Filmstrip(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;
            Directory.CreateDirectory(outputFolder);
            const int cols = 12; int cs = 200;
            var camGo = new GameObject("QA_FilmCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 40f; cam.nearClipPlane = 0.05f; cam.enabled = false;
            var rt = new RenderTexture(cs, cs, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var readTex = new Texture2D(cs, cs, TextureFormat.RGB24, false);
            var allRenderers = chars.ToDictionary(c => c, c => c.GetComponentsInChildren<Renderer>());
            var controlledBefore = chars.Where(c => c.IsControlled).ToList();
            bool rigWas = rig != null && rig.enabled;
            if (rig != null) rig.enabled = false;
            var wanderBefore = chars.ToDictionary(c => c, c => c.wander);
            foreach (var c in chars) { c.wander = false; c.SetControlled(false); }

            // rows top->bottom: for grounder ON then OFF: walk behind, walk side, run behind, run side
            string[] rowNames = { "Walk behind", "Walk side", "Walk front feet", "Run behind", "Run side", "Run front feet",
                                  "Crouch-walk behind", "Crouch-walk side", "Crouch-walk front",
                                  "Pick-up side", "Pick-up front 3/4", "Open-door side", "Open-door front 3/4" };
            foreach (var c in chars)
            {
                foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = kv.Key == c;
                Vector3 savedPos = c.transform.position; Quaternion savedRot = c.transform.rotation;
                var grounder = c.GetComponentInChildren<Ward13.Characters.FootIKGrounder>();
                var sheet = new Texture2D(cs * cols, cs * rowNames.Length, TextureFormat.RGB24, false);
                c.SetControlled(true);
                if (c.Crouching) c.ToggleCrouch();
                int rowIdx = 0;
                for (int ik = 0; ik < 1; ik++)
                {
                    for (int mode = 0; mode < 3; mode++)
                    {
                        bool run = mode == 1;
                        if (c.Crouching != (mode == 2)) c.ToggleCrouch();
                        for (int view = 0; view < 3; view++)
                        {
                            c.Drive(Vector3.zero, false);
                            Teleport(c, new Vector3(16f, 0.15f, -6f), Vector3.left);
                            yield return new WaitForSeconds(0.6f);
                            float t0 = Time.time;
                            while (Time.time - t0 < 1.6f) { c.Drive(Vector3.left, run); yield return null; }
                            int row = rowNames.Length - 1 - rowIdx;
                            for (int f = 0; f < cols; f++)
                            {
                                float tf = Time.time + 1f / 24f;
                                while (Time.time < tf) { c.Drive(Vector3.left, run); yield return null; }
                                yield return new WaitForEndOfFrame();
                                Transform t = c.transform; Vector3 p = t.position;
                                Vector3 eye = view == 0 ? p - t.forward * 3.2f + t.right * 0.4f + Vector3.up * 1.6f
                                            : view == 1 ? p + t.right * 2.6f + Vector3.up * 0.8f
                                            : p + t.forward * 1.6f + Vector3.up * 0.45f;
                                Vector3 look = p + Vector3.up * (view == 0 ? 0.9f : view == 1 ? 0.7f : 0.3f);
                                cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                                cam.targetTexture = rt; cam.Render();
                                RenderTexture.active = rt;
                                readTex.ReadPixels(new Rect(0, 0, cs, cs), 0, 0); readTex.Apply();
                                RenderTexture.active = null;
                                sheet.SetPixels(f * cs, row * cs, cs, cs, readTex.GetPixels());
                            }
                            rowIdx++;
                        }
                    }
                }
                if (c.Crouching) c.ToggleCrouch();
                // Bending / reaching: pick up from the floor and open a door, 12 frames spread over the whole action.
                Animator fa = c.GetComponentInChildren<Animator>();
                for (int action = 1; action <= 2; action++)
                {
                    for (int view = 0; view < 2; view++)
                    {
                        c.Drive(Vector3.zero, false);
                        Teleport(c, new Vector3(16f, 0.15f, -6f), Vector3.left);
                        yield return new WaitForSeconds(0.8f);
                        c.PlayAction(action);
                        yield return new WaitForSeconds(0.2f);
                        var info = fa.GetCurrentAnimatorStateInfo(0).IsTag("Action") ? fa.GetCurrentAnimatorStateInfo(0) : fa.GetNextAnimatorStateInfo(0);
                        float len = Mathf.Max(0.5f, info.length) * 0.9f;
                        float start = Time.time;
                        int row = rowNames.Length - 1 - rowIdx;
                        for (int f = 0; f < cols; f++)
                        {
                            float tf = start + len * f / (cols - 1);
                            while (Time.time < tf) yield return null;
                            yield return new WaitForEndOfFrame();
                            Transform t = c.transform; Vector3 p = t.position;
                            Vector3 eye = view == 0 ? p + t.right * 2.4f + Vector3.up * 0.9f
                                                    : p + t.forward * 2.2f + t.right * 1.2f + Vector3.up * 1.3f;
                            Vector3 look = p + Vector3.up * 0.65f;
                            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                            cam.targetTexture = rt; cam.Render();
                            RenderTexture.active = rt;
                            readTex.ReadPixels(new Rect(0, 0, cs, cs), 0, 0); readTex.Apply();
                            RenderTexture.active = null;
                            sheet.SetPixels(f * cs, row * cs, cs, cs, readTex.GetPixels());
                        }
                        rowIdx++;
                        float waitEnd = Time.time + 3f;
                        while (c.InAction && Time.time < waitEnd) yield return null;
                    }
                }
                c.Drive(Vector3.zero, false);
                c.SetControlled(false);
                Teleport(c, savedPos, savedRot * Vector3.forward);
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(outputFolder, "Filmstrip_" + c.name + ".jpg"), sheet.EncodeToJPG(88));
                Destroy(sheet);
            }
            foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = true;
            foreach (var c in chars) { c.wander = wanderBefore[c]; c.SetControlled(controlledBefore.Contains(c)); }
            if (rig != null) rig.enabled = rigWas;
            File.WriteAllText(Path.Combine(outputFolder, "FILMSTRIP_README.txt"), "Rows top->bottom: " + string.Join(", ", rowNames) + "; 12 frames at 24 fps.\n");
            Destroy(camGo); rt.Release();
            running = false;
            Debug.Log("[Ward 13] Filmstrip finished: " + outputFolder);
        }

        /// <summary>
        /// Stress pose test for clothing: every character is posed (bone rotations, animator paused) through a deep
        /// forward bend with a squat and a reach to the floor (frames 1-6), then both arms raised overhead (frames 7-12).
        /// Rows: side, front 3/4, back 3/4. Shows jacket / shirt stretching, shoulder balloons, body poking through.
        /// One image per character: Bend_&lt;name&gt;.jpg.
        /// </summary>
        public IEnumerator BendStress(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;
            Directory.CreateDirectory(outputFolder);
            const int cols = 12; int cs = 220;
            var camGo = new GameObject("QA_BendCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 40f; cam.nearClipPlane = 0.05f; cam.enabled = false;
            var rt = new RenderTexture(cs, cs, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var readTex = new Texture2D(cs, cs, TextureFormat.RGB24, false);
            var allRenderers = chars.ToDictionary(c => c, c => c.GetComponentsInChildren<Renderer>());
            bool rigWas = rig != null && rig.enabled;
            if (rig != null) rig.enabled = false;
            var wanderBefore = chars.ToDictionary(c => c, c => c.wander);
            var controlledBefore = chars.Where(c => c.IsControlled).ToList();
            foreach (var c in chars) { c.wander = false; c.SetControlled(false); }
            string[] rows = { "side", "front 3/4", "back 3/4" };
            var log = new StringBuilder("character,frame,phase,lowestFootCm\n");

            foreach (var c in chars)
            {
                foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = kv.Key == c;
                Vector3 savedPos = c.transform.position; Quaternion savedRot = c.transform.rotation;
                c.Drive(Vector3.zero, false);
                if (c.Crouching) c.ToggleCrouch();
                Teleport(c, new Vector3(16f, 0.15f, -6f), Vector3.left);
                yield return new WaitForSeconds(1.0f);   // settle into idle
                var a = c.GetComponentInChildren<Animator>();
                var grounder = c.GetComponentInChildren<Ward13.Characters.FootIKGrounder>();
                bool grWas = grounder != null && grounder.enabled;
                if (grounder != null) grounder.enabled = false;
                a.enabled = false;
                var poser = a.gameObject.AddComponent<QABendPoser>();
                poser.Init(a, c.transform);
                yield return null;
                var sheet = new Texture2D(cs * cols, cs * rows.Length, TextureFormat.RGB24, false);
                for (int f = 0; f < cols; f++)
                {
                    poser.phase = f < 6 ? 0 : 1;
                    poser.t = (f % 6) / 5f;
                    yield return null;                     // LateUpdate applies the pose, the frame skins it
                    yield return new WaitForEndOfFrame();
                    log.AppendLine($"{c.name},{f},{(f < 6 ? "bend" : "reach")},{poser.lastFootDrop * 100f:F1}");
                    for (int view = 0; view < rows.Length; view++)
                    {
                        Transform t = c.transform; Vector3 p = t.position;
                        Vector3 eye = view == 0 ? p + t.right * 2.6f + Vector3.up * 1.0f
                                    : view == 1 ? p + t.forward * 2.1f + t.right * 1.1f + Vector3.up * 1.5f
                                    : p - t.forward * 2.1f + t.right * 1.1f + Vector3.up * 1.6f;
                        Vector3 look = p + Vector3.up * 0.8f;
                        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                        cam.targetTexture = rt; cam.Render();
                        RenderTexture.active = rt;
                        readTex.ReadPixels(new Rect(0, 0, cs, cs), 0, 0); readTex.Apply();
                        RenderTexture.active = null;
                        sheet.SetPixels(f * cs, (rows.Length - 1 - view) * cs, cs, cs, readTex.GetPixels());
                    }
                }
                poser.Restore();
                Destroy(poser);
                a.enabled = true;
                if (grounder != null) grounder.enabled = grWas;
                Teleport(c, savedPos, savedRot * Vector3.forward);
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(outputFolder, "Bend_" + c.name + ".jpg"), sheet.EncodeToJPG(88));
                Destroy(sheet);
            }
            foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = true;
            foreach (var c in chars) { c.wander = wanderBefore[c]; c.SetControlled(controlledBefore.Contains(c)); }
            if (rig != null) rig.enabled = rigWas;
            File.WriteAllText(Path.Combine(outputFolder, "bend_log.csv"), log.ToString());
            File.WriteAllText(Path.Combine(outputFolder, "BEND_README.txt"), "Rows top->bottom: " + string.Join(", ", rows) +
                ". Frames 1-6: squat + bend forward 70 deg + reach to the floor. Frames 7-12: both arms raised overhead.\n");
            Destroy(camGo); rt.Release();
            running = false;
            Debug.Log("[Ward 13] Bend + reach stress finished: " + outputFolder);
        }

        /// <summary>
        /// Posture numbers for every character in Idle / Walk / Run (played in place): sideways body lean, shoulder and
        /// hip tilt, which way each knee points, foot toe-out and sole roll, and left/right leg lengths.
        /// Writes posture.csv (averages and worst values over 2 s per state).
        /// </summary>
        public IEnumerator Posture(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;
            Directory.CreateDirectory(outputFolder);
            var sb = new StringBuilder();
            sb.AppendLine("character,state,leanDeg,leanMaxAbs,shoulderTiltDeg,hipTiltDeg,kneeL_outDeg,kneeR_outDeg,footL_toeOutDeg,footR_toeOutDeg,footL_rollDeg,footR_rollDeg,legL_m,legR_m,upperL_m,upperR_m,lowerL_m,lowerR_m");
            var states = new (string n, float spd)[] { ("Idle", 0f), ("Walk", TestCharacterMover.RefWalk), ("Run", TestCharacterMover.RefRun) };
            foreach (var c in chars)
            {
                Animator a = c.GetComponentInChildren<Animator>();
                Transform B(HumanBodyBones b) => a.GetBoneTransform(b);
                Quaternion savedRot = c.transform.rotation;
                c.transform.rotation = Quaternion.identity;
                c.qaOverride = true; c.qaCrouch = false; c.idleVariant = 0f;
                foreach (var st in states)
                {
                    c.qaRefSpeed = st.spd;
                    yield return new WaitForSeconds(1.2f);
                    float lean = 0, leanMax = 0, sh = 0, hp = 0, kL = 0, kR = 0, fL = 0, fR = 0, rL = 0, rR = 0; int n = 0;
                    float end = Time.time + 2f;
                    while (Time.time < end)
                    {
                        yield return new WaitForEndOfFrame();
                        Transform t = c.transform; Vector3 right = t.right, fwd = t.forward;
                        Vector3 hipsMid = (B(HumanBodyBones.LeftUpperLeg).position + B(HumanBodyBones.RightUpperLeg).position) * 0.5f;
                        Vector3 neck = B(HumanBodyBones.Neck) != null ? B(HumanBodyBones.Neck).position : B(HumanBodyBones.Head).position;
                        Vector3 spine = neck - hipsMid;
                        float l = Mathf.Atan2(Vector3.Dot(spine, right), Vector3.Dot(spine, Vector3.up)) * Mathf.Rad2Deg; // + = leaning to the right
                        lean += l; leanMax = Mathf.Max(leanMax, Mathf.Abs(l));
                        Vector3 shl = B(HumanBodyBones.RightUpperArm).position - B(HumanBodyBones.LeftUpperArm).position;
                        Vector3 hpl = B(HumanBodyBones.RightUpperLeg).position - B(HumanBodyBones.LeftUpperLeg).position;
                        sh += Mathf.Atan2(shl.y, Vector3.Dot(shl, right)) * Mathf.Rad2Deg;
                        hp += Mathf.Atan2(hpl.y, Vector3.Dot(hpl, right)) * Mathf.Rad2Deg;
                        kL += KneeOut(B(HumanBodyBones.LeftUpperLeg), B(HumanBodyBones.LeftLowerLeg), B(HumanBodyBones.LeftFoot), right, fwd, -1f);
                        kR += KneeOut(B(HumanBodyBones.RightUpperLeg), B(HumanBodyBones.RightLowerLeg), B(HumanBodyBones.RightFoot), right, fwd, 1f);
                        FootAngles(a, true, fwd, right, out float toeL, out float rollL);
                        FootAngles(a, false, fwd, right, out float toeR, out float rollR);
                        fL += toeL; fR += toeR; rL += rollL; rR += rollR;
                        n++;
                    }
                    float D(Transform x, Transform y) => Vector3.Distance(x.position, y.position);
                    float uL = D(B(HumanBodyBones.LeftUpperLeg), B(HumanBodyBones.LeftLowerLeg)), uR = D(B(HumanBodyBones.RightUpperLeg), B(HumanBodyBones.RightLowerLeg));
                    float loL = D(B(HumanBodyBones.LeftLowerLeg), B(HumanBodyBones.LeftFoot)), loR = D(B(HumanBodyBones.RightLowerLeg), B(HumanBodyBones.RightFoot));
                    sb.AppendLine(string.Join(",", c.name, st.n, (lean / n).ToString("0.0"), leanMax.ToString("0.0"), (sh / n).ToString("0.0"), (hp / n).ToString("0.0"),
                        (kL / n).ToString("0.0"), (kR / n).ToString("0.0"), (fL / n).ToString("0.0"), (fR / n).ToString("0.0"), (rL / n).ToString("0.0"), (rR / n).ToString("0.0"),
                        (uL + loL).ToString("0.000"), (uR + loR).ToString("0.000"), uL.ToString("0.000"), uR.ToString("0.000"), loL.ToString("0.000"), loR.ToString("0.000")));
                }
                c.qaOverride = false;
                c.transform.rotation = savedRot;
            }
            File.WriteAllText(Path.Combine(outputFolder, "posture.csv"), sb.ToString());
            running = false;
            Debug.Log("[Ward 13] Posture report finished: " + outputFolder);
        }

        // Which way the knee points: angle of the knee (bend direction) away from straight ahead, + = outward.
        static float KneeOut(Transform hip, Transform knee, Transform ankle, Vector3 right, Vector3 fwd, float side)
        {
            Vector3 mid = Vector3.Lerp(hip.position, ankle.position, 0.5f);
            Vector3 k = knee.position - mid; k.y = 0f;
            if (k.magnitude < 0.005f) return 0f;   // leg straight: direction undefined
            return Mathf.Atan2(Vector3.Dot(k, right) * side, Vector3.Dot(k, fwd)) * Mathf.Rad2Deg;
        }

        // Toe-out (+ = toes turned outward) and sole roll (+ = foot rolled onto its outer edge), from the animated foot.
        static void FootAngles(Animator a, bool left, Vector3 fwd, Vector3 right, out float toeOut, out float roll)
        {
            Transform foot = a.GetBoneTransform(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
            Transform toe = a.GetBoneTransform(left ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
            float side = left ? -1f : 1f;
            Vector3 dir;
            if (toe != null) dir = toe.position - foot.position;
            else
            {
                // No toe bone mapped: use the avatar's foot goal rotation (its forward = foot forward).
                Quaternion q = a.GetBoneTransform(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot).rotation;
                dir = Vector3.ProjectOnPlane(foot.childCount > 0 ? foot.GetChild(0).position - foot.position : q * Vector3.forward, Vector3.zero);
            }
            Vector3 flat = dir; flat.y = 0f;
            toeOut = Mathf.Atan2(Vector3.Dot(flat, right) * side, Vector3.Dot(flat, fwd)) * Mathf.Rad2Deg;
            // Roll: the foot's side axis vs horizontal.
            Vector3 sideAxis = Vector3.Cross(Vector3.up, flat.sqrMagnitude > 1e-6f ? flat.normalized : fwd);
            Vector3 footSide = foot.rotation * Vector3.right;
            roll = Vector3.SignedAngle(Vector3.ProjectOnPlane(sideAxis, flat), Vector3.ProjectOnPlane(footSide, flat), flat) ;
            if (Mathf.Abs(roll) > 90f) roll -= Mathf.Sign(roll) * 180f;
            roll *= side;
        }

        /// <summary>
        /// Joint audit: plays Walk / Run / CrouchIdle / CrouchWalk in place, reads every Humanoid muscle each frame (after
        /// IK and posture tweaks) and reports muscles that hit their limit (|value| > 0.97 = the joint is being forced
        /// past its range, which is what a "broken" ankle/knee looks like), plus leg/foot muscle ranges.
        /// Runs each state with the foot grounder ON and OFF so its effect is visible. Writes joints.csv.
        /// </summary>
        public IEnumerator JointAudit(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;
            Directory.CreateDirectory(outputFolder);
            var sb = new StringBuilder();
            sb.AppendLine("character,state,grounder,muscle,min,max,framesAtLimit,frames");
            var states = new (string n, float spd, bool crouch)[] { ("Walk", TestCharacterMover.RefWalk, false), ("Run", TestCharacterMover.RefRun, false),
                ("CrouchIdle", 0f, true), ("CrouchWalk", TestCharacterMover.RefCrouch, true), ("PickUp", 0f, false), ("OpenDoor", 0f, false) };
            foreach (var c in chars)
            {
                Animator a = c.GetComponentInChildren<Animator>();
                var grounder = c.GetComponentInChildren<Ward13.Characters.FootIKGrounder>();
                var handler = new HumanPoseHandler(a.avatar, a.transform);
                var pose = new HumanPose();
                c.qaOverride = true;
                for (int g = 0; g < 2; g++)
                {
                    if (grounder != null) grounder.enabled = g == 0;
                    foreach (var st in states)
                    {
                        c.qaRefSpeed = st.spd; c.qaCrouch = st.crouch;
                        yield return new WaitForSeconds(1.2f);
                        bool isAction = st.n == "PickUp" || st.n == "OpenDoor";
                        if (isAction) { c.PlayAction(st.n == "PickUp" ? 1 : 2); yield return new WaitForSeconds(0.15f); }
                        int m = HumanTrait.MuscleCount;
                        var mn = new float[m]; var mx = new float[m]; var lim = new int[m];
                        for (int i = 0; i < m; i++) { mn[i] = 9f; mx[i] = -9f; }
                        int frames = 0; float end = Time.time + 2f;
                        while (isAction ? (c.InAction && Time.time < end + 4f) : Time.time < end)
                        {
                            yield return new WaitForEndOfFrame();
                            handler.GetHumanPose(ref pose);
                            for (int i = 0; i < m; i++)
                            {
                                float v = pose.muscles[i];
                                mn[i] = Mathf.Min(mn[i], v); mx[i] = Mathf.Max(mx[i], v);
                                if (Mathf.Abs(v) > 0.97f) lim[i]++;
                            }
                            frames++;
                        }
                        for (int i = 0; i < m; i++)
                        {
                            string name = HumanTrait.MuscleName[i];
                            bool leg = name.Contains("Leg") || name.Contains("Foot") || name.Contains("Toes") || name.Contains("Spine") || name.Contains("Chest");
                            if (lim[i] == 0 && !leg) continue;
                            sb.AppendLine(string.Join(",", c.name, st.n, g == 0 ? "on" : "off", name, mn[i].ToString("0.00"), mx[i].ToString("0.00"), lim[i], frames));
                        }
                    }
                }
                if (grounder != null) grounder.enabled = true;
                c.qaOverride = false; c.qaCrouch = false;
                handler.Dispose();
            }
            File.WriteAllText(Path.Combine(outputFolder, "joints.csv"), sb.ToString());
            running = false;
            Debug.Log("[Ward 13] Joint audit finished: " + outputFolder);
        }

        // Walk 0-1.5, run 1.5-3, stop 3-4, walk 4-5, crouch while walking 5-6.5, stand up while walking 6.5-7.5, turn back 7.5-9.
        static void SequenceInput(TestCharacterMover c, Vector3 dir, float t)
        {
            bool wantCrouch = t >= 5f && t < 6.5f;
            if (c.Crouching != wantCrouch) c.ToggleCrouch();
            if (t < 1.5f) c.Drive(dir, false);
            else if (t < 3f) c.Drive(dir, true);
            else if (t < 4f) c.Drive(Vector3.zero, false);
            else if (t < 7.5f) c.Drive(dir, false);
            else c.Drive(-dir, false);
        }

        void Measure(Transform foot, float rest, ref Vector3 prev, float dt, List<float> gaps, List<float> planted, ref float sinkMax, ref int sunk)
        {
            Vector3 p = foot.position;
            float g = GroundY(p);
            if (!float.IsNaN(g))
            {
                float gap = p.y - g - rest;   // 0 = planted like on flat ground, <0 = into the surface
                gaps.Add(gap);
                sinkMax = Mathf.Max(sinkMax, -gap);
                if (gap < -0.03f) sunk++;
                Vector3 v = (p - prev) / dt; v.y = 0f;
                if (v.magnitude < 0.25f) planted.Add(gap);
            }
            prev = p;
        }

        static readonly RaycastHit[] Hits = new RaycastHit[8];

        static float GroundY(Vector3 p)
        {
            int n = Physics.RaycastNonAlloc(p + Vector3.up * 0.6f, Vector3.down, Hits, 2f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.NaN, bestD = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (Hits[i].collider is CharacterController) continue;
                if (Hits[i].distance < bestD) { bestD = Hits[i].distance; best = Hits[i].point.y; }
            }
            return best;
        }

        static void Teleport(TestCharacterMover c, Vector3 pos, Vector3 facing)
        {
            var cc = c.GetComponent<CharacterController>();
            cc.enabled = false;
            c.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(new Vector3(facing.x, 0f, facing.z)));
            cc.enabled = true;
        }

        void Shoot(Camera cam, RenderTexture rt, Texture2D readTex, Texture2D sheet, Transform t, int col, int row)
        {
            Vector3 p = t.position;
            Vector3 eye = p + t.right * 2.6f + Vector3.up * 0.8f;
            cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(p + Vector3.up * 0.7f - eye));
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            readTex.ReadPixels(new Rect(0, 0, cell, cell), 0, 0);
            readTex.Apply();
            RenderTexture.active = null;
            sheet.SetPixels(col * cell, row * cell, cell, cell, readTex.GetPixels());
        }
    }
}
