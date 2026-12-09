using UnityEngine;

namespace Ward13.Story
{
    /// <summary>
    /// Puts a seated NPC exactly on its seat. The setup tool measures the real seat surface of the chair / bench
    /// (seatPoint). When the game starts, once the sitting animation is playing, this moves the model so the
    /// hips sit just above that surface, slightly behind the seat centre – no floating, no sinking.
    /// </summary>
    public class SeatAligner : MonoBehaviour
    {
        [Tooltip("Top of the seat cushion, measured from the furniture mesh by the setup tool.")]
        public Vector3 seatPoint;
        [Tooltip("Height of the hip joint above the seat surface.")]
        public float hipsAboveSeat = 0.11f;
        [Tooltip("How far behind the seat centre the hips are (thighs reach forward).")]
        public float hipsBehindCentre = 0.05f;

        Animator anim;
        AnimatorCullingMode culling;
        int frames;
        bool done;

        void Awake()
        {
            anim = GetComponentInChildren<Animator>();
            if (anim) { culling = anim.cullingMode; anim.cullingMode = AnimatorCullingMode.AlwaysAnimate; }
        }

        void LateUpdate()
        {
            if (done || anim == null || !anim.isHuman) return;
            if (++frames < 6) return;                                   // let the sitting pose settle
            var hips = anim.GetBoneTransform(HumanBodyBones.Hips);
            if (hips == null) { done = true; return; }
            Vector3 target = seatPoint + Vector3.up * hipsAboveSeat - transform.forward * hipsBehindCentre;
            anim.transform.position += target - hips.position;
            anim.cullingMode = culling;
            done = true;
        }
    }
}
