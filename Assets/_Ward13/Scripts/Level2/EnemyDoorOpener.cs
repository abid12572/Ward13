using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Ward13.Level2
{
    /// <summary>Lets an enemy open the closed doors that are on his path (same Interact() the player uses).</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyDoorOpener : MonoBehaviour
    {
        public float reach = 1.3f;             // metres, grows with his speed

        class Door { public IInteractable use; public Transform pivot; public Quaternion closed; public Vector3 centre; public float nextUse; }

        readonly List<Door> doors = new List<Door>();
        readonly Vector3[] corners = new Vector3[16];
        NavMeshAgent agent;
        float timer;

        void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            foreach (var d in FindObjectsByType<DoorInteractable>(FindObjectsSortMode.None)) Add(d, d.doorPivot, d.doorPivot);
            foreach (var d in FindObjectsByType<DoubleDoorInteractable>(FindObjectsSortMode.None)) Add(d, d.leftDoorPivot, d.rightDoorPivot);
        }

        void Add(IInteractable use, Transform a, Transform b)
        {
            Bounds box = default; bool first = true;
            foreach (Transform pivot in new[] { a, b })
                foreach (Renderer r in pivot.GetComponentsInChildren<Renderer>())
                    if (first) { box = r.bounds; first = false; } else box.Encapsulate(r.bounds);
            doors.Add(new Door { use = use, pivot = a, closed = a.localRotation, centre = box.center });
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || !agent.hasPath || agent.isStopped) return;
            timer = 0.1f;

            int count = agent.path.GetCornersNonAlloc(corners);
            float range = reach + agent.velocity.magnitude * 0.7f;
            foreach (Door door in doors)
            {
                if (Time.time < door.nextUse || Flat(door.centre - transform.position).magnitude > range) continue;
                if (Quaternion.Angle(door.pivot.localRotation, door.closed) > 20f) continue;      // already open
                for (int i = 0; i < count - 1; i++)
                    if (DistanceToLine(door.centre, i == 0 ? transform.position : corners[i], corners[i + 1]) < 0.6f)
                    {
                        door.use.Interact();
                        door.nextUse = Time.time + 2f;
                        break;
                    }
            }
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static float DistanceToLine(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 line = Flat(b - a), to = Flat(p - a);
            float t = Mathf.Clamp01(Vector3.Dot(to, line) / Mathf.Max(line.sqrMagnitude, 0.0001f));
            return (to - line * t).magnitude;
        }
    }
}
