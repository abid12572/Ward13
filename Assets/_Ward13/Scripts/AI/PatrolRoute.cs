using UnityEngine;

namespace Ward13.AI
{
    /// <summary>
    /// A loop of patrol points. Create an empty GameObject, add this component,
    /// and add empty child objects as the points (they are collected automatically
    /// in hierarchy order if the array is left empty).
    /// </summary>
    public class PatrolRoute : MonoBehaviour
    {
        [Tooltip("Patrol points in order. Leave empty to use this object's children.")]
        public Transform[] points;

        [Tooltip("Seconds the enemy waits at each point before moving on.")]
        public float waitAtPoint = 2f;

        [Tooltip("Off: A-B-C-A-B-C (loop). On: A-B-C-B-A (back and forth).")]
        public bool pingPong = false;

        int direction = 1;

        public int Count => points == null ? 0 : points.Length;

        void Awake()
        {
            if (points == null || points.Length == 0)
            {
                points = new Transform[transform.childCount];
                for (int i = 0; i < transform.childCount; i++)
                    points[i] = transform.GetChild(i);
            }
        }

        public Vector3 GetPoint(int index) => points[Mathf.Clamp(index, 0, Count - 1)].position;

        public int NextIndex(int current)
        {
            if (Count <= 1) return 0;
            if (!pingPong) return (current + 1) % Count;

            int next = current + direction;
            if (next >= Count || next < 0)
            {
                direction = -direction;
                next = current + direction;
            }
            return next;
        }

        public int NearestIndex(Vector3 position)
        {
            int best = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < Count; i++)
            {
                float d = (points[i].position - position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = i; }
            }
            return best;
        }

        void OnDrawGizmos()
        {
            Transform[] pts = points;
            if (pts == null || pts.Length == 0)
            {
                pts = new Transform[transform.childCount];
                for (int i = 0; i < transform.childCount; i++) pts[i] = transform.GetChild(i);
            }
            Gizmos.color = new Color(0.2f, 0.8f, 1f);
            for (int i = 0; i < pts.Length; i++)
            {
                if (pts[i] == null) continue;
                Gizmos.DrawWireSphere(pts[i].position, 0.25f);
                bool lastPoint = i == pts.Length - 1;
                if (lastPoint && pingPong) continue;
                Transform next = pts[lastPoint ? 0 : i + 1];
                if (next != null) Gizmos.DrawLine(pts[i].position, next.position);
            }
        }
    }
}
