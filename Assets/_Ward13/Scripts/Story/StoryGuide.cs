using UnityEngine;
using UnityEngine.AI;

namespace Ward13.Story
{
    /// <summary>
    /// Glowing guide line on the floor from the player to the current objective (next NPC, the bed, the
    /// elevator). Uses the hospital's baked NavMesh to follow the corridors and doors.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class StoryGuide : MonoBehaviour
    {
        public Material lineMaterial;
        public float width = 0.09f;
        public float heightAboveFloor = 0.04f;
        public float hideWhenCloserThan = 2.2f;
        public float refreshInterval = 0.2f;

        LineRenderer line;
        NavMeshPath path;
        Transform player;
        float nextRefresh;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.alignment = LineAlignment.TransformZ;              // lies flat on the floor
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            line.widthMultiplier = width;
            line.numCornerVertices = 4;
            line.numCapVertices = 4;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            if (lineMaterial) line.sharedMaterial = lineMaterial;
            line.positionCount = 0;
            path = new NavMeshPath();
        }

        void Update()
        {
            if (Time.time < nextRefresh) return;
            nextRefresh = Time.time + refreshInterval;

            var story = HospitalStory.Instance;
            Transform target = story ? story.CurrentTarget : null;
            if (player == null) { var p = PlayerFreeze.FindPlayer(); if (p) player = p.transform; }
            if (target == null || player == null || DialogueUI.IsOpen || PlayerFreeze.Frozen) { line.positionCount = 0; return; }

            if (Vector3.Distance(Flat(player.position), Flat(target.position)) < hideWhenCloserThan) { line.positionCount = 0; return; }
            if (!SampleFloor(player.position, out var a) || !SampleFloor(target.position, out var b) ||
                !NavMesh.CalculatePath(a, b, NavMesh.AllAreas, path) || path.corners.Length < 2)
            {
                line.positionCount = 0;
                return;
            }

            var c = path.corners;
            line.positionCount = c.Length;
            for (int i = 0; i < c.Length; i++) line.SetPosition(i, c[i] + Vector3.up * heightAboveFloor);
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 3f);
            line.widthMultiplier = width * pulse;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        /// <summary>
        /// Nearest navmesh point on the FLOOR near p. Bed and desk tops are tiny separate navmesh islands, so a point
        /// on them is skipped and the search widens in a ring around p until it finds floor (y close to 0).
        /// </summary>
        public static bool SampleFloor(Vector3 p, out Vector3 result)
        {
            p.y = 0.05f;   // the hospital is a single floor
            foreach (float r in new[] { 0f, 0.5f, 0.9f, 1.3f, 1.8f })
                for (int k = 0; k < (r == 0f ? 1 : 12); k++)
                {
                    Vector3 q = p + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * r;
                    if (NavMesh.SamplePosition(q, out var hit, 0.6f, NavMesh.AllAreas) && hit.position.y < 0.2f)
                    {
                        result = hit.position;
                        return true;
                    }
                }
            result = p;
            return false;
        }
    }
}
