using System.Collections.Generic;
using UnityEngine;

namespace Ward13.Tools
{
    /// <summary>
    /// Test-only (QA bend stress): poses a paused humanoid by rotating its bones in world space around the
    /// character's right / forward axes, so the result is the same on every rig. phase 0 = squat, bend forward and
    /// reach to the floor; phase 1 = both arms raised overhead. t = 0..1. Feet are kept on the ground.
    /// </summary>
    public class QABendPoser : MonoBehaviour
    {
        public int phase;
        public float t;
        public float lastFootDrop;

        Animator _a;
        Transform _root;
        readonly Dictionary<Transform, (Vector3 pos, Quaternion rot)> _rest = new Dictionary<Transform, (Vector3, Quaternion)>();
        Transform _hips;

        public void Init(Animator a, Transform characterRoot)
        {
            _a = a; _root = characterRoot;
            _hips = a.GetBoneTransform(HumanBodyBones.Hips);
            foreach (var tr in _hips.GetComponentsInChildren<Transform>()) _rest[tr] = (tr.localPosition, tr.localRotation);
        }

        public void Restore()
        {
            foreach (var kv in _rest) { kv.Key.localPosition = kv.Value.pos; kv.Key.localRotation = kv.Value.rot; }
        }

        Transform B(HumanBodyBones b) => _a.GetBoneTransform(b);

        // Rotate a bone in world space about an axis through its own pivot.
        static void Rot(Transform b, Vector3 axis, float deg)
        {
            if (b == null || Mathf.Abs(deg) < 0.001f) return;
            b.rotation = Quaternion.AngleAxis(deg, axis) * b.rotation;
        }

        void LateUpdate()
        {
            if (_a == null) return;
            Restore();
            Vector3 right = _root.right, fwd = _root.forward;
            float e = t * t * (3f - 2f * t);   // ease in-out
            float footBefore = Mathf.Min(B(HumanBodyBones.LeftFoot).position.y, B(HumanBodyBones.RightFoot).position.y);

            if (phase == 0)
            {
                // Squat: thighs forward, shins back (knees bend ~70 deg), then the torso folds forward ~70 deg in total.
                foreach (var side in new[] { (HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot),
                                             (HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot) })
                {
                    Rot(B(side.Item1), right, -45f * e);
                    Rot(B(side.Item2), right, 75f * e);
                    Rot(B(side.Item3), right, -30f * e);
                }
                Rot(_hips, right, 25f * e);   // pelvis tips forward (whole upper body follows)
                // legs were rotated before the hips: undo the hip tilt on the thighs so the knees stay where they were
                Rot(B(HumanBodyBones.LeftUpperLeg), right, -25f * e);
                Rot(B(HumanBodyBones.RightUpperLeg), right, -25f * e);
                Rot(B(HumanBodyBones.Spine), right, 18f * e);
                Rot(B(HumanBodyBones.Chest), right, 15f * e);
                Rot(B(HumanBodyBones.UpperChest), right, 10f * e);
                Rot(B(HumanBodyBones.Neck), right, -20f * e);
                Rot(B(HumanBodyBones.Head), right, -15f * e);
                // Arms: swing forward and down towards the floor in front of the feet, slight elbow bend.
                Rot(B(HumanBodyBones.RightUpperArm), right, -75f * e);
                Rot(B(HumanBodyBones.LeftUpperArm), right, -55f * e);
                Rot(B(HumanBodyBones.RightUpperArm), fwd, 8f * e);
                Rot(B(HumanBodyBones.LeftUpperArm), fwd, -8f * e);
                Rot(B(HumanBodyBones.RightLowerArm), right, -15f * e);
                Rot(B(HumanBodyBones.LeftLowerArm), right, -25f * e);
            }
            else
            {
                // Reach overhead (high shelf / door frame): both arms swing forward and up to ~170 deg, slight back arch.
                Rot(B(HumanBodyBones.RightUpperArm), right, -165f * e);
                Rot(B(HumanBodyBones.LeftUpperArm), right, -150f * e);
                Rot(B(HumanBodyBones.RightUpperArm), fwd, 10f * e);
                Rot(B(HumanBodyBones.LeftUpperArm), fwd, -10f * e);
                Rot(B(HumanBodyBones.RightLowerArm), right, -10f * e);
                Rot(B(HumanBodyBones.LeftLowerArm), right, -20f * e);
                Rot(B(HumanBodyBones.Chest), right, -6f * e);
                Rot(B(HumanBodyBones.Head), right, -12f * e);
            }

            // Keep the lowest foot on its original height.
            float footAfter = Mathf.Min(B(HumanBodyBones.LeftFoot).position.y, B(HumanBodyBones.RightFoot).position.y);
            lastFootDrop = footBefore - footAfter;
            _hips.position += Vector3.up * lastFootDrop;
        }
    }
}
