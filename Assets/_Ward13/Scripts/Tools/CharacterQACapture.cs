using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only QA: for every character in the Character Test scene, plays Idle / Walk / Run / CrouchIdle /
    /// CrouchWalk in place, renders front / side / close-up shots into one contact sheet per character, and
    /// writes measurements (foot heights, body yaw, foot-plant speed) to a report.
    /// Output: CharacterWork/_QA/&lt;run&gt;/ (outside Assets, so nothing is imported or committed).
    /// Started from Ward 13 > Tools > QA Capture (Play mode).
    /// </summary>
    public class CharacterQACapture : MonoBehaviour
    {
        public CharacterTestRig rig;
        public string outputFolder;
        public int cell = 256;
        public bool running;

        struct StateDef { public string name; public float refSpeed; public bool crouch; public float idleVar, runVar, crouchVar; public bool bind; }

        // Sheet rows (top to bottom). Variants let us compare candidate clips side by side.
        static readonly StateDef[] States =
        {
            new StateDef { name = "BindPose(no animation)", bind = true },
            new StateDef { name = "Idle(Breathing)", idleVar = 0f },
            new StateDef { name = "Idle(A)", idleVar = 1f },
            new StateDef { name = "Idle(B)", idleVar = 2f },
            new StateDef { name = "Walk", refSpeed = TestCharacterMover.RefWalk },
            new StateDef { name = "Run", refSpeed = TestCharacterMover.RefRun },
            new StateDef { name = "CrouchIdle", crouch = true },
            new StateDef { name = "CrouchWalk", refSpeed = TestCharacterMover.RefCrouch, crouch = true },
        };


        static readonly StateDef[] QuickStates =
        {
            new StateDef { name = "BindPose(no animation)", bind = true },
            new StateDef { name = "Idle(A)", idleVar = 1f },
            new StateDef { name = "Walk", refSpeed = TestCharacterMover.RefWalk },
            new StateDef { name = "Run", refSpeed = TestCharacterMover.RefRun },
            new StateDef { name = "CrouchIdle", crouch = true },
            new StateDef { name = "CrouchWalk", refSpeed = TestCharacterMover.RefCrouch, crouch = true },
        };
        public bool quick;

        // Sheet columns: what each cell shows.
        static readonly string[] Columns = { "Front", "Front+0.3s", "Side", "Side+0.3s", "3/4 back", "Upper body", "Feet side", "Feet+0.3s" };

        public IEnumerator Run(List<TestCharacterMover> chars)
        {
            running = true;
            Application.runInBackground = true;   // keep capturing even if the editor window loses focus
            Directory.CreateDirectory(outputFolder);
            var report = new StringBuilder();
            report.AppendLine("character,state,hipsY,footMinY_L,footMinY_R,toeMinY_L,toeMinY_R,bodyYawDeg,plantSpeed,targetSpeed,slideRatio,humanScale,plantRefSpeed");

            var camGo = new GameObject("QA_Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 35f;
            cam.nearClipPlane = 0.05f;
            cam.enabled = false;
            var rt = new RenderTexture(cell, cell, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var readTex = new Texture2D(cell, cell, TextureFormat.RGB24, false);

            var allRenderers = chars.ToDictionary(c => c, c => c.GetComponentsInChildren<Renderer>());

            foreach (var c in chars)
            {
                // Isolate: hide everyone else.
                foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = kv.Key == c;
                Vector3 savedPos = c.transform.position;
                Quaternion savedRot = c.transform.rotation;
                c.transform.rotation = Quaternion.identity;

                Animator anim = c.GetComponentInChildren<Animator>();
                float h = c.GetComponent<CharacterController>().height;
                StateDef[] states = quick ? QuickStates : States;

                var sheet = new Texture2D(cell * Columns.Length, cell * states.Length, TextureFormat.RGB24, false);
                c.qaOverride = true;

                for (int s = 0; s < states.Length; s++)
                {
                    c.qaRefSpeed = states[s].refSpeed;
                    c.qaCrouch = states[s].crouch;
                    c.idleVariant = states[s].idleVar;
                    c.runVariant = states[s].runVar;
                    c.crouchVariant = states[s].crouchVar;
                    if (states[s].bind) { anim.Rebind(); anim.enabled = false; yield return null; }
                    else
                    {
                        anim.enabled = true;
                        yield return new WaitForSeconds(1.2f);   // let transitions settle
                        // Measure over 2 seconds.
                        yield return Measure(c, anim, states[s], report);
                    }

                    Transform t = c.transform;
                    Vector3 fwd = t.forward, right = t.right, up = Vector3.up, p = t.position;
                    float midY = states[s].crouch ? h * 0.35f : h * 0.5f;
                    float dist = h * 1.9f;
                    int row = states.Length - 1 - s;   // first state at the top of the image

                    for (int col = 0; col < Columns.Length; col++)
                    {
                        if (col == 1 || col == 3 || col == 7) yield return new WaitForSeconds(0.3f);
                        Vector3 eye, look;
                        switch (col)
                        {
                            case 0: case 1: eye = p + fwd * dist + up * midY; look = p + up * midY; break;
                            case 2: case 3: eye = p + right * dist + up * midY; look = p + up * midY; break;
                            case 4: eye = p + (-fwd + right).normalized * dist + up * (midY + 0.3f); look = p + up * midY; break;
                            case 5:
                            {
                                float sy = states[s].crouch ? h * 0.55f : h * 0.78f;
                                eye = p + fwd * 1.3f + up * sy; look = p + up * sy; break;
                            }
                            default: eye = p + right * 1.1f + up * 0.25f; look = p + up * 0.15f; break;
                        }
                        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                        cam.targetTexture = rt;
                        cam.Render();
                        RenderTexture.active = rt;
                        readTex.ReadPixels(new Rect(0, 0, cell, cell), 0, 0);
                        readTex.Apply();
                        RenderTexture.active = null;
                        sheet.SetPixels(col * cell, row * cell, cell, cell, readTex.GetPixels());
                    }
                }

                anim.enabled = true;
                c.qaOverride = false;
                c.qaCrouch = false;
                c.idleVariant = 0f;
                c.runVariant = 0f;
                c.crouchVariant = 0f;
                c.transform.SetPositionAndRotation(savedPos, savedRot);
                sheet.Apply();
                File.WriteAllBytes(Path.Combine(outputFolder, c.name + ".png"), sheet.EncodeToJPG(88));
                Destroy(sheet);
            }

            foreach (var kv in allRenderers) foreach (var r in kv.Value) r.enabled = true;
            File.WriteAllText(Path.Combine(outputFolder, "metrics.csv"), report.ToString());
            File.WriteAllText(Path.Combine(outputFolder, "README.txt"),
                "Each <character>.png: rows top->bottom = " + string.Join(", ", States.Select(x => x.name)) + "\n" +
                "Columns left->right = " + string.Join(", ", Columns) + "\n" +
                "metrics.csv: heights in metres relative to the character root; bodyYaw = humanoid body facing vs character facing;\n" +
                "plantSpeed = how fast a planted foot moves backwards (should match targetSpeed; slideRatio far from 1 = foot sliding).\n");
            Destroy(camGo);
            rt.Release();
            running = false;
            Debug.Log("[Ward 13] QA capture finished: " + outputFolder);
        }

        IEnumerator Measure(TestCharacterMover c, Animator anim, StateDef st, StringBuilder report)
        {
            Transform t = c.transform;
            Transform lf = anim.GetBoneTransform(HumanBodyBones.LeftFoot), rf = anim.GetBoneTransform(HumanBodyBones.RightFoot);
            Transform lt = anim.GetBoneTransform(HumanBodyBones.LeftToes), rtoe = anim.GetBoneTransform(HumanBodyBones.RightToes);
            Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);

            var samples = new List<(float t, Vector3 l, Vector3 r)>();
            var phases = new List<float>();
            float hipsSum = 0f, yawSum = 0f; int n = 0;
            float lMin = 9f, rMin = 9f, ltMin = 9f, rtMin = 9f;
            float end = Time.time + 2f;
            while (Time.time < end)
            {
                yield return new WaitForEndOfFrame();
                Vector3 l = t.InverseTransformPoint(lf.position), r = t.InverseTransformPoint(rf.position);
                samples.Add((Time.time, l, r));
                phases.Add(anim.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f);
                lMin = Mathf.Min(lMin, l.y); rMin = Mathf.Min(rMin, r.y);
                if (lt != null) ltMin = Mathf.Min(ltMin, t.InverseTransformPoint(lt.position).y);
                if (rtoe != null) rtMin = Mathf.Min(rtMin, t.InverseTransformPoint(rtoe.position).y);
                hipsSum += t.InverseTransformPoint(hips.position).y;
                // Body facing from the bones: hips line (upper legs) + shoulder line (upper arms).
                Vector3 hipLine = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg).position - anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position;
                Vector3 shLine = anim.GetBoneTransform(HumanBodyBones.RightUpperArm).position - anim.GetBoneTransform(HumanBodyBones.LeftUpperArm).position;
                Vector3 bf = Vector3.Cross((hipLine.normalized + shLine.normalized), Vector3.up); bf.y = 0f;
                yawSum += Vector3.SignedAngle(t.forward, bf, Vector3.up);
                n++;
            }

            // Foot-plant speed: while a foot is within 3 cm of its lowest point it should move backwards at the move speed.
            var plant = new List<float>();
            for (int i = 1; i < samples.Count; i++)
            {
                float dt = samples[i].t - samples[i - 1].t;
                if (dt <= 0f) continue;
                if (samples[i].l.y < lMin + 0.03f) plant.Add(-(samples[i].l.z - samples[i - 1].l.z) / dt);
                if (samples[i].r.y < rMin + 0.03f) plant.Add(-(samples[i].r.z - samples[i - 1].r.z) / dt);
            }
            // Crouch walk: find the cycle phase where BOTH feet are flat on the ground (best held crouch-idle pose).
            if (st.name == "CrouchWalk" && samples.Count > 0)
            {
                int best = 0; float bestScore = float.MaxValue;
                for (int i = 0; i < samples.Count; i++)
                {
                    float score = Mathf.Max(samples[i].l.y - lMin, samples[i].r.y - rMin);
                    if (score < bestScore) { bestScore = score; best = i; }
                }
                File.AppendAllText(Path.Combine(outputFolder, "crouch_phase.txt"),
                    $"{c.name}: best phase {phases[best]:0.000} (both feet within {bestScore * 100f:0.0} cm of the ground)\n");
            }

            plant.Sort();
            float plantSpeed = plant.Count > 0 ? plant[plant.Count / 2] : 0f;
            float target = st.refSpeed * c.humanScale;
            float ratio = target > 0.01f ? plantSpeed / target : 0f;

            report.AppendLine(string.Join(",", c.name, st.name, (hipsSum / n).ToString("0.000"), lMin.ToString("0.000"), rMin.ToString("0.000"),
                ltMin.ToString("0.000"), rtMin.ToString("0.000"), (yawSum / n).ToString("0.0"), plantSpeed.ToString("0.00"),
                target.ToString("0.00"), ratio.ToString("0.00"), c.humanScale.ToString("0.000"),
                (c.humanScale > 0f ? plantSpeed / c.humanScale : 0f).ToString("0.00")));
        }
    }
}
