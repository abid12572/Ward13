using UnityEngine;

namespace Ward13.Story
{
    /// <summary>Remembers where the setup tool placed an object, so a re-run can tell if you moved it by hand.</summary>
    public class AutoPlacedPose : MonoBehaviour
    {
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;

        public bool MovedByHand =>
            (transform.localPosition - position).sqrMagnitude > 1e-6f || Quaternion.Angle(transform.localRotation, rotation) > 0.1f;
    }
}
