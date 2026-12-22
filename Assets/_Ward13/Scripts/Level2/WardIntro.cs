using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// The story scenes of Ward 13:
    /// 1. Opening: the lift is dead, footprints lead to a patient room.
    /// 2. Adam (Patient 27) appears there and explains what happened and what to do. The objectives start here.
    /// 3. When the power comes back Dr. Hale wakes up: the camera shows him leaving the surgery.
    /// All lines can be changed in the Inspector.
    /// </summary>
    public class WardIntro : MonoBehaviour
    {
        [Header("Scene objects")]
        public GameObject adam;
        public Transform adamView;             // camera while Adam talks
        public EnemyAI hale;                   // switched off until the power is back
        public Transform haleView;             // camera while Dr. Hale wakes up
        public float adamDistance = 4.4f;
        public int haleFirstPoint = 3;         // patrol point he walks to first

        [Header("Lines")]
        public DialogueLine[] opening =
        {
            new DialogueLine("Thought", "Ward 13. Kareem told me never to press that button."),
            new DialogueLine("Thought", "The lift is dead. I have to find another way out."),
            new DialogueLine("Thought", "Footprints. Bare feet, in blood... and they are still wet."),
            new DialogueLine("Hint", "WASD to walk.  Shift to run.  C to crouch.  E to use things.  Follow the footprints."),
        };
        public DialogueLine[] adamStory =
        {
            new DialogueLine("???", "You followed me. Good. Nobody has come here since the fire."),
            new DialogueLine("{player}", "Who... what are you?"),
            new DialogueLine("Adam", "Adam. Bed 27. Dr. Hale promised to cure us. He only wanted to see how much pain we could take."),
            new DialogueLine("Adam", "The night of the fire he locked the doors from the outside. Twenty-six people burned. He never stopped working."),
            new DialogueLine("{player}", "How do I get out of here?"),
            new DialogueLine("Adam", "The emergency exit, at the far end. It needs power, and Hale's keycard."),
            new DialogueLine("Adam", "I pulled out the four fuses to stop his machines, and hid them in the rooms near here. Put them back."),
            new DialogueLine("Adam", "But be careful. When the lights come on... he wakes up."),
        };
        public DialogueLine[] haleWakes =
        {
            new DialogueLine("Adam", "The lights... He is awake."),
            new DialogueLine("Adam", "His keycard is in locker 13. The code is hidden where only his patients carry it: in my bones."),
            new DialogueLine("Adam", "Look at my X-rays in the Examination room. If he sees you, run, or hide in a corridor locker."),
        };

        public static bool Playing { get; private set; }

        void Awake()
        {
            Playing = false;
            PlayerFreeze.Set(false);                        // the flag survives scene changes (elevator ride, earlier ending)
            Show(false);
            hale.gameObject.SetActive(false);
        }

        IEnumerator Start()
        {
            if (ScreenFader.Instance.Alpha > 0f) StartCoroutine(ScreenFader.Instance.FadeTo(0f, 2f));      // coming out of the lift
            yield return new WaitForSeconds(1f);
            yield return Talk(opening);

            while (PlayerStealth.Current == null || DistanceToAdam() > adamDistance) yield return null;
            yield return AdamScene();

            while (!WardProgress.Instance.PowerOn) yield return null;
            yield return new WaitForSeconds(1.2f);
            yield return HaleScene();
        }

        float DistanceToAdam()
        {
            Vector3 d = PlayerStealth.Current.transform.position - adam.transform.position; d.y = 0f;
            return d.magnitude;
        }

        IEnumerator AdamScene()
        {
            Playing = true;
            PlayerFreeze.Set(true);
            yield return Flicker(adam.transform.position, true);
            UseCamera(adamView);
            yield return new WaitForSeconds(0.8f);
            yield return Talk(adamStory);
            PlayerFreeze.Set(true);
            yield return Flicker(adam.transform.position, false);
            PlayerFreeze.Set(false);
            WardProgress.Instance.HeardStory();
            Playing = false;
        }

        IEnumerator HaleScene()
        {
            Playing = true;
            PlayerStealth.Current.IsHidden = true;          // he cannot notice the player during the scene
            PlayerFreeze.Set(true);
            ScreenFader fader = ScreenFader.Instance;
            fader.SetColor(Color.black);
            yield return fader.FadeTo(1f, 0.35f);
            UseCamera(haleView);
            hale.gameObject.SetActive(true);
            yield return null;
            yield return fader.FadeTo(0f, 0.5f);
            hale.PatrolIndex = haleFirstPoint;
            hale.ChangeState(hale.Patrol);                  // walks out of the surgery

            StartCoroutine(WatchHale());
            yield return new WaitForSeconds(1.2f);
            yield return Talk(haleWakes);

            Playing = false;
            PlayerStealth.Current.IsHidden = false;
            PlayerFreeze.Set(false);
        }

        IEnumerator WatchHale()
        {
            Transform cam = Camera.main.transform;
            while (Playing)
            {
                Quaternion look = Quaternion.LookRotation(hale.transform.position + Vector3.up * 1.35f - cam.position);
                cam.rotation = Quaternion.Slerp(cam.rotation, look, 2.5f * Time.deltaTime);
                yield return null;
            }
        }

        static IEnumerator Talk(IList<DialogueLine> lines)
        {
            bool done = false;
            DialogueUI.Instance.Play(lines, () => done = true);
            while (!done) yield return null;
        }

        static void UseCamera(Transform view) => Camera.main.transform.SetPositionAndRotation(view.position, view.rotation);

        /// <summary>The lamps near a place go out for a moment; Adam appears or disappears in the dark.</summary>
        IEnumerator Flicker(Vector3 place, bool adamVisible)
        {
            var lamps = new List<FlickerLight>();
            foreach (var lamp in FindObjectsByType<FlickerLight>(FindObjectsSortMode.None))
                if (Vector3.Distance(lamp.transform.position, place) < 12f) lamps.Add(lamp);
            for (int i = 0; i < 3; i++)
            {
                foreach (var lamp in lamps) { lamp.enabled = false; lamp.GetComponent<Light>().enabled = false; }
                yield return new WaitForSeconds(i == 1 ? 0.5f : 0.12f);
                if (i == 1) Show(adamVisible);
                foreach (var lamp in lamps) lamp.enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
        }

        void Show(bool on)
        {
            foreach (var r in adam.GetComponentsInChildren<Renderer>(true)) r.enabled = on;
        }
    }
}
