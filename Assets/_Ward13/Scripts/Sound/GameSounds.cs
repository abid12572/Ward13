using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Ward13.AI;
using Ward13.Characters;
using Ward13.Horror;
using Ward13.Level2;
using Ward13.Story;

namespace Ward13.Sound
{
    /// <summary>
    /// Listens to the game and plays the sounds that belong to it: footsteps, doors, buttons, Dr. Hale, heartbeat,
    /// chase music, breathing in the locker, the nurse's wheelchair, the background of the hospital
    /// and the distant noises of Ward 13. The hospital uses the hospital_ sounds, Ward 13 the ward_ sounds.
    /// It is created automatically and stays for the whole game. Sounds of the puzzles are played by the puzzles.
    /// </summary>
    public class GameSounds : MonoBehaviour
    {
        const float RunSpeed = 2.4f;           // metres per second, faster than this is running

        // Loudness of the backgrounds (0 = silent, 1 = full)
        const float HospitalBackground = 0.16f, WardBackground = 0.16f, WardDrone = 0.08f, NightMusic = 0.1f;

        class Door { public Transform pivot; public Quaternion closed; public float angle; public bool open; }
        class Walker { public Transform body; public NavMeshAgent agent; public AudioSource loop; public float walked, volume; }

        readonly List<Door> doors = new List<Door>();
        readonly List<Walker> movers = new List<Walker>();                // nurse and crawler: a loop while they move
        readonly Dictionary<EnemyAI, float> haleWalked = new Dictionary<EnemyAI, float>();
        AudioSource chaseMusic, breath, hospital, drone, wardAir;
        bool ward;                             // Ward 13 has its own, creepier set of doors, steps and distant noises
        float nextScare;
        CharacterController player;
        ThirdPersonMovement controls;
        float walked, lastSpotted = -99f, search;

        static bool Female => PlayerFreeze.PlayerName == "Areeba";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            var sounds = new GameObject("Game Sounds").AddComponent<GameSounds>();
            DontDestroyOnLoad(sounds.gameObject);
        }

        void Start() => Connect();

        void OnEnable()
        {
            SceneManager.sceneLoaded += SceneLoaded;
            EnemyAI.AnyChaseStarted += Spotted;
            PlayerHealth.Hurt += Hurt;
            PlayerHealth.Died += Died;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= SceneLoaded;
            EnemyAI.AnyChaseStarted -= Spotted;
            PlayerHealth.Hurt -= Hurt;
            PlayerHealth.Died -= Died;
            AudioListener.pause = false;
        }

        void SceneLoaded(Scene scene, LoadSceneMode mode) => Connect();

        /// <summary>Finds the doors, buttons and characters of the new scene.</summary>
        void Connect()
        {
            doors.Clear(); movers.Clear(); haleWalked.Clear();
            foreach (var d in FindObjectsByType<DoorInteractable>(FindObjectsSortMode.None)) AddDoor(d.doorPivot);
            foreach (var d in FindObjectsByType<DoubleDoorInteractable>(FindObjectsSortMode.None)) AddDoor(d.leftDoorPivot);
            foreach (var b in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None)) b.onClick.AddListener(() => Sfx.Play("ui_click", 0.7f));

            var here = new GameObject("Scene Sounds").transform;           // goes away with the scene
            foreach (var n in FindObjectsByType<NurseAlarm>(FindObjectsSortMode.None)) AddMover(n, "wheelchair", 0.5f, 14f);
            foreach (var c in FindObjectsByType<CrawlerHunt>(FindObjectsSortMode.None)) AddMover(c, "crawler_drag", 0.9f, 16f);
            hospital = SceneManager.GetActiveScene().name == "Hospital_V2" ? Sfx.Loop("hospital_day", here, 0f) : null;
            ward = SceneManager.GetActiveScene().name == "Ward13";
            drone = ward ? Sfx.Loop("ward_drone", here, 0f) : null;
            wardAir = null;                                                // the wind and hum that belong to the Ward 13 scene
            if (ward) foreach (var s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (s.clip && s.clip.name == "W13_Ward_Ambience") wardAir = s;
            if (wardAir) wardAir.volume = WardBackground;
            nextScare = Time.time + 25f;
            chaseMusic = breath = null;
            if (FindFirstObjectByType<ThreatFeedback>() is ThreatFeedback feedback && feedback)
            {
                chaseMusic = Sfx.Loop("chase_music", here, 0f);
                breath = Sfx.Loop(Female ? "breath_scared_female" : "breath_scared_male", here, 0f);
                feedback.heartbeat = Sfx.Loop("heartbeat", here, 0f);      // ThreatFeedback sets its volume and speed
            }
        }

        void AddDoor(Transform pivot)
        {
            if (pivot) doors.Add(new Door { pivot = pivot, closed = pivot.localRotation });
        }

        void AddMover(Component who, string sound, float volume, float range) =>
            movers.Add(new Walker { body = who.transform, agent = who.GetComponent<NavMeshAgent>(), loop = Sfx.Loop(sound, who.transform, 0f, range), volume = volume });

        void Update()
        {
            AudioListener.pause = PauseMenu.IsPaused;
            if (PauseMenu.IsPaused) return;
            PlayerSteps();
            HaleSteps();
            foreach (Door door in doors) Watch(door);

            foreach (Walker m in movers)
                if (m.loop) Fade(m.loop, m.agent && m.agent.velocity.magnitude > 0.1f ? m.volume : 0f, 3f);
            if (hospital) Fade(hospital, HospitalStory.IsNight ? 0f : HospitalBackground, 0.5f);
            if ((hospital || ward) && GameSettings.MusicSource) Fade(GameSettings.MusicSource, hospital && HospitalStory.IsNight ? NightMusic : 0f, 0.3f);     // the menu music only at night

            bool chase = false;
            foreach (EnemyAI enemy in EnemyAI.Active) chase |= enemy.IsChasing;
            bool hiding = PlayerStealth.Current && PlayerStealth.Current.IsHidden && !WardIntro.Playing;
            if (chaseMusic)
            {
                if (chase && chaseMusic.volume <= 0f) chaseMusic.Play();   // every chase starts at the beginning
                Fade(chaseMusic, chase ? 0.55f : 0f, chase ? 1.5f : 0.25f);
            }
            if (drone) Fade(drone, chase || WardProgress.Instance.Escaped ? 0f : WardDrone, 0.3f);
            if (ward && !chase && Time.time > nextScare) Scare();
            if (breath) Fade(breath, hiding ? 0.6f : 0f, 1.5f);
        }

        /// <summary>Now and then something is heard in the dark: a door, a moan, a whisper, knocking in the walls.</summary>
        void Scare()
        {
            nextScare = Time.time + Random.Range(18f, 40f);
            if (!player || WardIntro.Playing || DialogueUI.IsOpen || WardProgress.Instance.Escaped) return;
            Vector2 side = Random.insideUnitCircle.normalized * Random.Range(7f, 13f);
            Sfx.At("creep_#", player.transform.position + new Vector3(side.x, 1f, side.y), 0.65f, 26f);
        }

        static void Fade(AudioSource source, float volume, float speed) =>
            source.volume = Mathf.MoveTowards(source.volume, volume, speed * Time.deltaTime);

        // ------------------------------------------------------------ footsteps
        void PlayerSteps()
        {
            if (!player)
            {
                if ((search -= Time.deltaTime) > 0f) return;               // the player is spawned after the scene starts
                search = 0.5f;
                var character = FindFirstObjectByType<PlayableCharacterAnimator>();
                if (!character) return;
                player = character.GetComponent<CharacterController>();
                controls = character.GetComponent<ThirdPersonMovement>();
            }
            Vector3 v = player.velocity; v.y = 0f;
            float speed = controls && controls.enabled ? v.magnitude : 0f;
            if (Step(ref walked, speed)) Sfx.Play(ward ? "ward_step_#" : "hospital_step_#", speed > RunSpeed ? (ward ? 0.3f : 0.5f) : (ward ? 0.15f : 0.25f));
        }

        void HaleSteps()
        {
            foreach (EnemyAI enemy in EnemyAI.Active)
            {
                haleWalked.TryGetValue(enemy, out float far);
                if (Step(ref far, enemy.Agent.velocity.magnitude)) Sfx.At("hale_step_#", enemy.transform.position, 1f, 20f);
                haleWalked[enemy] = far;
            }
        }

        /// <summary>True when the next foot touches the floor.</summary>
        static bool Step(ref float far, float speed)
        {
            float stride = speed > RunSpeed ? 1.25f : 0.72f;
            if (speed < 0.3f) { far = stride * 0.6f; return false; }
            far += speed * Time.deltaTime;
            if (far < stride) return false;
            far = 0f;
            return true;
        }

        // ------------------------------------------------------------ doors
        void Watch(Door door)
        {
            if (!door.pivot) return;
            float angle = Quaternion.Angle(door.pivot.localRotation, door.closed);
            if (!door.open && angle > 3f && angle > door.angle) { door.open = true; Sfx.At(ward ? "ward_door_open_#" : "hospital_door_open", door.pivot.position, ward ? 0.75f : 0.6f, ward ? 18f : 12f); }
            else if (door.open && angle < 14f && angle < door.angle) { door.open = false; Sfx.At(ward ? "ward_door_close" : "hospital_door_close", door.pivot.position, ward ? 0.75f : 0.6f, ward ? 20f : 12f); }
            door.angle = angle;                // the angle of the last frame tells whether the door is opening or closing
        }

        // ------------------------------------------------------------ Dr. Hale and the player
        void Spotted(EnemyAI enemy)
        {
            if (Time.time - lastSpotted < 10f) return;
            lastSpotted = Time.time;
            Sfx.At("hale_spot", enemy.transform.position + Vector3.up * 1.6f, 1f, 45f);
        }

        void Hurt()
        {
            Sfx.Play("hale_hit", 0.9f);
            Sfx.Play(Female ? "player_hurt_female_#" : "player_hurt_male_#", 0.8f);
        }

        void Died(EnemyAI enemy)
        {
            Sfx.Play("hale_hit");
            Sfx.Play("player_death", 0.9f);
        }
    }
}
