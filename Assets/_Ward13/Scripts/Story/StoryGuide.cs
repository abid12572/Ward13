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

            Vector3 from = player.position, to = target.position;
            if (Vector3.Distance(Flat(from), Flat(to)) < hideWhenCloserThan) { line.positionCount = 0; return; }
            if (!NavMesh.SamplePosition(from, out var a, 2.5f, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(to, out var b, 2.5f, NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path) || path.corners.Length < 2)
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
    }
}
