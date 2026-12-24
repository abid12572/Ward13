using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ward13.Sound;
using Ward13.AI;
using Ward13.Horror;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>
    /// The story scenes of Ward 13:
    /// 1. Opening: the lift is dead, bloody footprints lead to a patient room.
    /// 2. Adam's ghost waits there. The footprints are his. He explains what happened and what to do.
    /// 3. When the power comes back Dr. Hale wakes up: the camera shows him leaving the surgery.
    /// All lines can be changed in the Inspector.
    /// </summary>
    public class WardIntro : MonoBehaviour
    {
        [Header("Scene objects")]
        public GameObject adam;
        public Animator adamAnimator;
        public EnemyAI hale;                   // switched off until the power is back
        public Transform haleView;             // camera while Dr. Hale wakes up
        public float adamDistance = 2.8f;
        public int haleFirstPoint = 3;         // patrol point he walks to first

        [Header("Lines")]
        public DialogueLine[] opening =
        {
            new DialogueLine("Thought", "Ward 13… Kareem chacha ne isi button se mana kiya tha."),
            new DialogueLine("Thought", "Lift band ho gayi hai. Wapas jane ka koi raasta nahi. Doosra exit dhoondna parega."),
            new DialogueLine("Thought", "Yeh kya… khoon ke qadmon ke nishaan? Nange paon… aur abhi tak geele hain."),
            new DialogueLine("Thought", "Jaise koi chahta ho ke main us ke peeche aaun."),
            new DialogueLine("Hint", "WASD se chalo  ·  Shift se bhaago  ·  E se cheezein use karo"),
        };
        public DialogueLine[] adamStory =
        {
            new DialogueLine("???", "Tum aa gaye. Mujhe laga tum bhi dar kar ruk jao ge."),
            new DialogueLine("{player}", "K-kaun ho tum? Yeh nishaan… tumhare hain?"),
            new DialogueLine("Adam", "Adam. Bed number 27. Haan, yeh mere hi qadam hain. Us raat se aaj tak sookhe nahi."),
            new DialogueLine("Adam", "Dr. Hale kehta tha woh hamara ilaaj kar raha hai. Asal mein woh dekhta tha insaan kitna dard seh sakta hai."),
            new DialogueLine("{player}", "To Ward 13 sach mein tha… aur woh aag?"),
            new DialogueLine("Adam", "Jis raat aag lagi, us ne darwaze bahar se lock kar diye. Chabees log zinda jal gaye."),
            new DialogueLine("{player}", "Mujhe yahan se nikalna hai. Please, koi raasta batao."),
            new DialogueLine("Adam", "Raasta hai. Ward ke end pe emergency exit. Par usay power chahiye, aur Hale ka keycard."),
            new DialogueLine("Adam", "Us ki machines rokne ke liye main ne chaar fuse nikaal kar chhupa diye thay. Unhein wapas lagana hoga."),
            new DialogueLine("Adam", "Mere nishaan ke peeche chalna, main raasta dikhata rahoon ga. Bas yaad rakhna… lights aayen gi to woh bhi jaag jaye ga."),
        };
        public DialogueLine[] haleWakes =
        {
            new DialogueLine("Adam", "Lights aa gayin… woh jaag gaya."),
            new DialogueLine("Adam", "Us ka keycard locker 13 mein hai. Aur code us ne wahan chhupaya hai jahan koi dekhta nahi… meri haddiyon mein."),
            new DialogueLine("Adam", "Examination room mein mere X-rays dekho. Agar woh tumhein dekh le to rukna mat. Bhaago, ya corridor ke locker mein chhup jao."),
        };

        public static bool Playing { get; private set; }

        void Awake()
        {
            Playing = false;
            PlayerFreeze.Set(false);                        // the flag survives scene changes (elevator ride, earlier ending)
            Show(false);
            hale.gameObject.SetActive(false);
        }

        void Update() => adamAnimator.SetBool("Talk", Playing && DialogueUI.OtherSpeaks);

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
            Sfx.Play("adam_appear", 0.8f);
            yield return LampFlicker.Blackout(adam.transform.position, 12f, 0.6f, () => Show(true));

            // both of them in the picture, like the talks in the hospital
            Transform look = DialogueCamera.Begin(PlayerStealth.Current.transform, adam.transform, true);
            Vector3 direction = look.position - adam.transform.position; direction.y = 0f;
            adam.transform.rotation = Quaternion.LookRotation(direction);
            yield return new WaitForSeconds(0.8f);
            yield return Talk(adamStory);

            PlayerFreeze.Set(true);
            yield return LampFlicker.Blackout(adam.transform.position, 12f, 0.6f, () => Show(false));
            DialogueCamera.End();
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
            Camera.main.transform.SetPositionAndRotation(haleView.position, haleView.rotation);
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

        void Show(bool on)
        {
            foreach (var r in adam.GetComponentsInChildren<Renderer>(true)) r.enabled = on;
        }
    }
}
