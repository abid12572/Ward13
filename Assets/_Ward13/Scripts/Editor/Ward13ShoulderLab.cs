#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ward13.EditorTools
{
    /// <summary>
    /// Shoulder A/B testing. Ward 13 > Tools > Shoulder Variant > A..E applies one set of Humanoid arm settings to
    /// Player 1 (edit mode); then press Play and run Ward 13 > Tools > QA Quick Player 1 to capture it.
    /// The variant chosen for the game is applied to every character by Ward 13 > 3. Import Rigged Characters.
    /// </summary>
    public static class Ward13ShoulderLab
    {
        public struct Variant { public string label; public float upperArmTwist; public float armDownMin; }   // armDownMin NaN = default

        public static readonly Variant[] Variants =
        {
            new Variant { label = "A_default", upperArmTwist = 0.5f, armDownMin = float.NaN },
            new Variant { label = "B_twist0", upperArmTwist = 0f, armDownMin = float.NaN },
            new Variant { label = "C_twist1", upperArmTwist = 1f, armDownMin = float.NaN },
            new Variant { label = "D_armDown45", upperArmTwist = 0.5f, armDownMin = -45f },
            new Variant { label = "E_armDown50_twist1", upperArmTwist = 1f, armDownMin = -50f },
            new Variant { label = "F_armDown50", upperArmTwist = 0.5f, armDownMin = -50f },
            new Variant { label = "G_armDown54", upperArmTwist = 0.5f, armDownMin = -54f },
        };

        public const string PrefKey = "W13_ShoulderVariant";

        /// <summary>
        /// Chosen for the game after the A/B tests (QA 25 Nov + 2 Dec): limiting how far the upper arm drops stops the
        /// auto-rigged shoulder skin from ballooning when the A-pose arms come down to the sides. -45 was smoothest but
        /// pushed the arms outward in the crouch; -50 keeps most of the shoulder fix and lets crouch arms hang closer.
        /// Twist distribution made no visible difference.
        /// </summary>
        public static Variant GameDefault => Variants[5];

        [MenuItem("Ward 13/Tools/Shoulder Variant/A default")] static void VA() => ApplyToPlayer1(0);
        [MenuItem("Ward 13/Tools/Shoulder Variant/B twist 0")] static void VB() => ApplyToPlayer1(1);
        [MenuItem("Ward 13/Tools/Shoulder Variant/C twist 1")] static void VC() => ApplyToPlayer1(2);
        [MenuItem("Ward 13/Tools/Shoulder Variant/D arm-down -45")] static void VD() => ApplyToPlayer1(3);
        [MenuItem("Ward 13/Tools/Shoulder Variant/E arm-down -50 + twist 1")] static void VE() => ApplyToPlayer1(4);
        [MenuItem("Ward 13/Tools/Shoulder Variant/F arm-down -50")] static void VF() => ApplyToPlayer1(5);
        [MenuItem("Ward 13/Tools/Shoulder Variant/G arm-down -54")] static void VG() => ApplyToPlayer1(6);

        static void ApplyToPlayer1(int i)
        {
            if (Application.isPlaying) { EditorUtility.DisplayDialog("Ward 13", "Stop Play mode first.", "OK"); return; }
            const string path = "Assets/_Ward13/Models/Characters/Player1/Player1_rigged.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(path);
            imp.humanDescription = Apply(imp.humanDescription, Variants[i]);
            imp.SaveAndReimport();
            EditorPrefs.SetString(PrefKey, Variants[i].label);
            Debug.Log("[Ward 13] Player 1 shoulder variant applied: " + Variants[i].label);
        }

        /// <summary>Returns a copy of the description with the variant's arm settings (upper-arm limits reset first).</summary>
        public static HumanDescription Apply(HumanDescription hd, Variant v)
        {
            hd.upperArmTwist = v.upperArmTwist;
            HumanBone[] bones = hd.human.ToArray();
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i].humanName != "LeftUpperArm" && bones[i].humanName != "RightUpperArm") continue;
                if (float.IsNaN(v.armDownMin)) { bones[i].limit = new HumanLimit { useDefaultValues = true }; continue; }

                int boneIndex = System.Array.IndexOf(HumanTrait.BoneName, bones[i].humanName);
                Vector3 min = Vector3.zero, max = Vector3.zero;
                for (int dof = 0; dof < 3; dof++)
                {
                    int m = HumanTrait.MuscleFromBone(boneIndex, dof);
                    if (m < 0) continue;
                    float dMin = HumanTrait.GetMuscleDefaultMin(m), dMax = HumanTrait.GetMuscleDefaultMax(m);
                    if (HumanTrait.MuscleName[m].Contains("Down-Up")) dMin = v.armDownMin;
                    min[dof] = dMin; max[dof] = dMax;
                }
                bones[i].limit = new HumanLimit { useDefaultValues = false, min = min, max = max, center = Vector3.zero };
            }
            hd.human = bones;
            return hd;
        }
    }
}
#endif
