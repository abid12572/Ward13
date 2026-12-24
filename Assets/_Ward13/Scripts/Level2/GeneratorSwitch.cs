using UnityEngine;
using Ward13.Sound;
using Ward13.Story;

namespace Ward13.Level2
{
    /// <summary>Puzzle 6: needs the key from the safe and all four breakers, then a few pulls to start. Every pull can be heard far away.</summary>
    public class GeneratorSwitch : MonoBehaviour, IStoryInteractable
    {
        public int pullsNeeded = 3;
        public float noiseRadius = 35f;     // metres
        public Renderer statusLight;
        public Material greenLight;
        public Light[] exitLights;          // white lights that show the way out

        int pulls;

        void Start()
        {
            foreach (Light l in exitLights) l.enabled = false;
        }

        public void Interact()
        {
            if (WardProgress.Instance.GeneratorOn) { WardProgress.Say("Generator chal raha hai."); return; }

            if (!WardProgress.Instance.HasGeneratorKey) { WardProgress.Say("Chabi ke bagair nahi chalega. Hale ke office mein dekhna parega."); return; }
            if (!WardProgress.Instance.BreakersOn) { WardProgress.Say("Breaker band hain. Electrical Control room saamne hai."); return; }

            pulls++;
            WardProgress.MakeNoise(transform.position, noiseRadius);
            Sfx.At(pulls < pullsNeeded ? "generator_cough" : "generator_start", transform.position, 1f, 35f);
            if (pulls < pullsNeeded) { WardProgress.Say(pulls == 1 ? "Khans kar band ho gaya… us ne zaroor suna hoga. Dobara!" : "Bas thora sa aur. Dobara!"); return; }

            Sfx.Loop("generator_run", transform, 0.7f, 28f, 2.3f);
            statusLight.sharedMaterial = greenLight;
            foreach (Light l in exitLights) l.enabled = true;
            WardProgress.Instance.StartedGenerator();
            AdamGuide.Speak("Chal gaya! Ab exit ki taraf BHAAGO!");
        }
    }
}
