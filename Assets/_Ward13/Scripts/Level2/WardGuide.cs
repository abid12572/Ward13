using UnityEngine;
using UnityEngine.AI;
using Ward13.AI;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// Bloody bare footprints that lead to the current objective, as if Patient 27 shows the way.
    /// Only the next few metres are visible; they fade in ahead of the player and fade out behind him.
    /// </summary>
    public class WardGuide : MonoBehaviour
    {
        public Material footprint;
        public float stepLength = 0.62f;       // metres between two prints
        public float footGap = 0.11f;          // left / right of the path
        public float visibleAhead = 8f;
        public Vector2 size = new Vector2(0.17f, 0.38f);

        const int Count = 24;
        readonly Renderer[] prints = new Renderer[Count];
        readonly float[] alpha = new float[Count], wanted = new float[Count];
        MaterialPropertyBlock block;
        NavMeshPath path;
        float timer;

        void Awake()
        {
            path = new NavMeshPath();
            block = new MaterialPropertyBlock();
            for (int i = 0; i < Count; i++)
            {
                GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(quad.GetComponent<Collider>());
                quad.name = "Footprint";
                quad.transform.SetParent(transform, false);
                prints[i] = quad.GetComponent<Renderer>();
                prints[i].sharedMaterial = footprint;
                prints[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                prints[i].enabled = false;
            }
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) { timer = 0.2f; PlacePrints(); }

            for (int i = 0; i < Count; i++)
            {
                alpha[i] = Mathf.MoveTowards(alpha[i], wanted[i], Time.deltaTime * 1.5f);
                prints[i].enabled = alpha[i] > 0.01f;
                block.SetColor("_BaseColor", new Color(1f, 1f, 1f, alpha[i]));
                prints[i].SetPropertyBlock(block);
            }
        }

        void PlacePrints()
        {
            for (int i = 0; i < Count; i++) wanted[i] = 0f;
            if (PlayerStealth.Current == null || PlayerFreeze.Frozen) return;
            Vector3 player = PlayerStealth.Current.transform.position;
            Transform target = WardProgress.Instance.Target(player);
            if (!target) return;
            if (!StoryGuide.SampleFloor(player, out Vector3 from) || !StoryGuide.SampleFloor(target.position, out Vector3 to)) return;
            if (!NavMesh.CalculatePath(to, from, NavMesh.AllAreas, path)) return;

            // Walk the path from the goal back to the player. Counting from the goal keeps every print on its place.
            Vector3[] corners = path.corners;
            float total = 0f;
            for (int i = 1; i < corners.Length; i++) total += Vector3.Distance(corners[i - 1], corners[i]);

            float walked = 0f;
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 a = corners[i - 1], b = corners[i];
                float length = Vector3.Distance(a, b);
                if (length < 0.01f) continue;
                Vector3 toGoal = (a - b) / length;
                for (int step = Mathf.CeilToInt(walked / stepLength); step * stepLength < walked + length; step++)
                {
                    float ahead = total - step * stepLength;             // metres in front of the player
                    if (ahead < 0.9f || ahead > visibleAhead) continue;
                    int slot = step % Count;
                    float side = step % 2 == 0 ? 1f : -1f;
                    Vector3 p = b + toGoal * (walked + length - step * stepLength) + Vector3.Cross(Vector3.up, toGoal) * (footGap * side);
                    p.y = 0.022f;
                    Transform t = prints[slot].transform;
                    t.SetPositionAndRotation(p, Quaternion.LookRotation(Vector3.down, toGoal));
                    t.localScale = new Vector3(size.x * side, size.y, 1f);
                    wanted[slot] = Mathf.Clamp01((visibleAhead - ahead) / 3f);
                }
                walked += length;
            }
        }
    }
}
